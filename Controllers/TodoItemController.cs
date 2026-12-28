using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoItemsController : ControllerBase
{
  private readonly TodoContext _context;

  public TodoItemsController(TodoContext context)
  {
    _context = context;
  }

  // GET: api/TodoItems
  [HttpGet]
  public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodoItems()
  {
    return await _context.TodoItems.ToListAsync();
  }

  // GET: api/TodoItems/5
  [HttpGet("{id}")]
  public async Task<ActionResult<TodoItem>> GetTodoItem(long id)
  {
    var todoItem = await _context.TodoItems.FindAsync(id);

    if (todoItem == null)
      return NotFound();

    return todoItem;
  }

  // POST: api/TodoItems
  [HttpPost]
  public async Task<ActionResult<TodoItem>> CreateTodoItem(TodoItem todoItem)
  {
    _context.TodoItems.Add(todoItem);
    await _context.SaveChangesAsync();

    return CreatedAtAction(
        nameof(GetTodoItem),
        new { id = todoItem.Id },
        todoItem
    );
  }

  // PUT: api/TodoItems/5
  [HttpPut("{id}")]
  public async Task<IActionResult> UpdateTodoItem(long id, TodoItem todoItem)
  {
    if (id != todoItem.Id)
      return BadRequest("ID mismatch.");

    var existingTodo = await _context.TodoItems.FindAsync(id);

    if (existingTodo == null)
      return NotFound();

    existingTodo.Name = todoItem.Name;
    existingTodo.IsComplete = todoItem.IsComplete;

    await _context.SaveChangesAsync();

    return NoContent();
  }

  // DELETE: api/TodoItems/5
  [HttpDelete("{id}")]
  public async Task<IActionResult> DeleteTodoItem(long id)
  {
    var todoItem = await _context.TodoItems.FindAsync(id);

    if (todoItem == null)
      return NotFound();

    _context.TodoItems.Remove(todoItem);
    await _context.SaveChangesAsync();

    return NoContent();
  }
}