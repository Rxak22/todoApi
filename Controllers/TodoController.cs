using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;

namespace TodoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodoController(TodoDbContext context) : ControllerBase
    {

        private readonly TodoDbContext _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Todo>>> GetTodo()
        {
            var todo = await _context.Todos.OrderByDescending(t => t.id).ToListAsync();

            return Ok(todo);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult> GetTodoById(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo is null)
                return NotFound();

            return Ok(todo);
        }

        [HttpPost]
        public async Task<ActionResult> AddTodo(Todo todo)
        {
            if (todo is null)
                return BadRequest();

            _context.Todos.Add(todo);

            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTodoById), new { id = todo.id }, todo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(Todo todo, int id)
        {
            if (id != todo.id)
                return BadRequest("ID mismatch");

            var existTodo = await _context.Todos.FindAsync(id);
            if (existTodo == null)
                return NotFound();

            existTodo.title = todo.title;
            existTodo.isCompleted = todo.isCompleted;

            await _context.SaveChangesAsync();

            return NoContent();

        }

        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateStatus(Todo todo, int id)
        {
            //if (id != todo.id)
            //    return BadRequest("ID mismatch");

            var status = await _context.Todos.FindAsync(id);

            if (status is null)
                return NotFound();

            status.isCompleted = todo.isCompleted;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
                return NotFound();

            _context.Todos.Remove(todo);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
