using Api.Models;
using Microsoft.AspNetCore.Mvc;
namespace TodoApi.Data;
public interface ITodoRepository
{
    Task<object> GetAllAsync( int pageNumber = 1, int pageSize = 10, string? search = null);
    Task<Todo?> GetByIdAsync(int id);
    Task<int> CreateAsync(Todo todo);
    Task<bool> UpdateAsync(Todo todo);
    Task<bool> DeleteAsync(int id);
}