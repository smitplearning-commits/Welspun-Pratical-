
using Api.Models;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Data;

namespace TodoApi.Controllers;

[ApiController]
[Route("todos")]
public class TodosController : ControllerBase
{
    private readonly ITodoRepository _repo;

    public TodosController(ITodoRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1,[FromQuery] int pageSize = 10,[FromQuery] string? search = null)
    {
        return Ok(await _repo.GetAllAsync(pageNumber,pageSize,search));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Todo>> GetById(int id)
    {
        var todo = await _repo.GetByIdAsync(id);
        if (todo is null)
        {
            return NotFound();
        }
        return todo;
    }

    [HttpPost]
    public async Task<ActionResult<Todo>> Create(TodoRequest request)
    {
        var todo = new Todo
        {
            Title = request.Title.Trim(),
            Completed = request.Completed,
            UserId = request.UserId
        };
        todo.Id = await _repo.CreateAsync(todo);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, todo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Todo>> Update(int id, TodoRequest request)
    {
        if (request.Id is not null && request.Id != id)
        {
            return BadRequest(new { message = "Id in URL and body do not match." });
        }

        var todo = new Todo
        {
            Id = id,
            Title = request.Title.Trim(),
            Completed = request.Completed,
            UserId = request.UserId
        };

        var updated = await _repo.UpdateAsync(todo);
        if (!updated)
        {
            return NotFound();
        }
        return todo;
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _repo.DeleteAsync(id);
        if (!deleted)
        {
            return NotFound();
        }
        return NoContent();
    }
}