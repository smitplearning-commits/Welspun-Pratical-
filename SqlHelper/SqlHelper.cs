using System.Collections.Concurrent;
using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;

namespace SqlHelperLibrary;

public static class SqlHelper
{
    private static readonly ConcurrentDictionary<Type, Dictionary<string, PropertyInfo>> PropertyCache = new();


    public static Task<int> ExecuteNonQueryAsync(
        string connectionString, string procedureName,
        SqlParameter[]? parameters = null, CancellationToken cancellationToken = default) =>
        ExecuteAsync(connectionString, procedureName, parameters,
            command => command.ExecuteNonQueryAsync(cancellationToken), cancellationToken);
    public static Task<object?> ExecuteScalarAsync(
        string connectionString, string procedureName,
        SqlParameter[]? parameters = null, CancellationToken cancellationToken = default) =>
        ExecuteAsync(connectionString, procedureName, parameters,
            command => command.ExecuteScalarAsync(cancellationToken), cancellationToken);


    public static async Task<T?> ExecuteScalarAsync<T>(string connectionString, string procedureName,SqlParameter[]? parameters = null, CancellationToken cancellationToken = default)
    {
        var value = await ExecuteScalarAsync(connectionString, procedureName, parameters, cancellationToken);

        return value is null or DBNull ? default : (T)ConvertValue(value, typeof(T));
    }

    
    public static Task<DataTable> GetDataTableAsync(
        string connectionString, string procedureName,
        SqlParameter[]? parameters = null, CancellationToken cancellationToken = default) =>
        ExecuteAsync(connectionString, procedureName, parameters, async command =>
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var table = new DataTable();
            table.Load(reader);
            return table;
        }, cancellationToken);

    public static Task<(TSingle? Single, List<TList> List)> QueryMultipleAsync<TSingle, TList>(
    string connectionString,
    string procedureName,
    SqlParameter[]? parameters = null,
    CancellationToken cancellationToken = default)
    where TSingle : class, new()
    where TList : class, new()
    {
        return ExecuteAsync(
            connectionString,
            procedureName,
            parameters,
            async command =>
            {
                await using var reader =
                    await command.ExecuteReaderAsync(cancellationToken);

                // First result set: Single record
                TSingle? single = null;

                if (await reader.ReadAsync(cancellationToken))
                {
                    single = Map<TSingle>(reader);
                }

                // Second result set: List of records
                var list = new List<TList>();

                if (await reader.NextResultAsync(cancellationToken))
                {
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        list.Add(Map<TList>(reader));
                    }
                }

                return (single, list);
            },
            cancellationToken);
    }
    public static Task<List<T>> QueryAsync<T>(
        string connectionString, string procedureName,
        SqlParameter[]? parameters = null, CancellationToken cancellationToken = default)
        where T : class, new() =>
        ExecuteAsync(connectionString, procedureName, parameters, async command =>
        {
            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            var items = new List<T>();
            while (await reader.ReadAsync(cancellationToken))
            {
                items.Add(Map<T>(reader));
            }
            return items;
        }, cancellationToken);
    public static async Task<T?> QuerySingleAsync<T>(
        string connectionString, string procedureName,
        SqlParameter[]? parameters = null, CancellationToken cancellationToken = default)
        where T : class, new()
    {
        var items = await QueryAsync<T>(connectionString, procedureName, parameters, cancellationToken);

        return items.FirstOrDefault();
    }

    private static async Task<TResult> ExecuteAsync<TResult>(
        string connectionString, string procedureName, SqlParameter[]? parameters,
        Func<SqlCommand, Task<TResult>> execute, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        ArgumentException.ThrowIfNullOrWhiteSpace(procedureName);

        await using var connection = new SqlConnection(connectionString);
        await using var command = new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        if (parameters is { Length: > 0 })
        {
            command.Parameters.AddRange(parameters);
        }

        try
        {
            await connection.OpenAsync(cancellationToken);
            return await execute(command);
        }
        finally
        {
            command.Parameters.Clear();
        }
    }

    private static T Map<T>(SqlDataReader reader) where T : class, new()
    {
        var properties = PropertyCache.GetOrAdd(typeof(T), type => type
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite)
            .ToDictionary(p => p.Name, StringComparer.OrdinalIgnoreCase));

        var item = new T();

        for (var i = 0; i < reader.FieldCount; i++)
        {
            if (!reader.IsDBNull(i) && properties.TryGetValue(reader.GetName(i), out var property))
            {
                property.SetValue(item, ConvertValue(reader.GetValue(i), property.PropertyType));
            }
        }

        return item;
    }

    private static object ConvertValue(object value, Type type)
    {
        var targetType = Nullable.GetUnderlyingType(type) ?? type;

        if (targetType.IsInstanceOfType(value)) return value;
        if (targetType.IsEnum) return Enum.ToObject(targetType, value);

        return Convert.ChangeType(value, targetType);
    }
}