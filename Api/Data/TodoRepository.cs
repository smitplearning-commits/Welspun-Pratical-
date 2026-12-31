using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Api.Models;
using Microsoft.Data.SqlClient;
using SqlHelperLibrary;

namespace TodoApi.Data
{
    public sealed class TodoRepository : ITodoRepository, IDisposable
    {
        private readonly string _connectionString;
        private bool _disposed;

        public TodoRepository(IConfiguration config)
        {
            _connectionString = config.GetConnectionString("Default");

            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException(
                    "Connection string 'Default' is missing.");
            }
        }

        public async Task<object> GetAllAsync(
    int pageNumber,
    int pageSize,
    string? search)
        {
            SqlParameter[] parameters =
            {
        new("@PageNumber", SqlDbType.Int) { Value = pageNumber },
        new("@PageSize", SqlDbType.Int) { Value = pageSize },
        new("@Search", SqlDbType.NVarChar, 200)
        {
            Value = (object?)search ?? DBNull.Value
        }
    };
            
            var (single, list) =
                await SqlHelper.QueryMultipleAsync<TotalCount, Todo>(
                    _connectionString,
                    "dbo.usp_Todo_GetAll",
                    parameters);

            return new 
            {
                Count = single?.count ?? 0,
                Todo = list
            };
        }
        public Task<Todo> GetByIdAsync(int id)
        {
            return SqlHelper.QuerySingleAsync<Todo>(
                _connectionString,
                "dbo.usp_Todo_GetById",
                new SqlParameter[]
                {
                    IdParameter(id)
                });
        }

        public Task<int> CreateAsync(Todo todo)
        {
            return SqlHelper.ExecuteScalarAsync<int>(_connectionString, "dbo.usp_Todo_Create",TodoParameters(todo));
        }

        public async Task<bool> UpdateAsync(Todo todo)
        {
            List<SqlParameter> parameters =
                new List<SqlParameter>(TodoParameters(todo));

            parameters.Add(IdParameter(todo.Id));

            int result = await SqlHelper.ExecuteScalarAsync<int>(
                _connectionString,
                "dbo.usp_Todo_Update",
                parameters.ToArray());

            return result > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            int result = await SqlHelper.ExecuteScalarAsync<int>(
                _connectionString,
                "dbo.usp_Todo_Delete",
                new SqlParameter[]
                {
                    IdParameter(id)
                });

            return result > 0;
        }

        private static SqlParameter IdParameter(int id)
        {
            return new SqlParameter("@Id", SqlDbType.Int)
            {
                Value = id
            };
        }

        private static SqlParameter[] TodoParameters(Todo todo)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@Title", SqlDbType.NVarChar, 200)
                {
                    Value = (object)todo.Title ?? DBNull.Value
                },

                new SqlParameter("@Completed", SqlDbType.Bit)
                {
                    Value = todo.Completed
                },

                new SqlParameter("@UserId", SqlDbType.Int)
                {
                    Value = todo.UserId
                }
            };
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
        }
    }
}