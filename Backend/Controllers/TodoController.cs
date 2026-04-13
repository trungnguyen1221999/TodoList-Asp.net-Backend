using Microsoft.AspNetCore.Mvc;
using Backend.Services;
using Backend.Models;
namespace Backend.Controllers
{
    [ApiController]
    [Route("api/todos")]
    public class TodoController : ControllerBase
    {
        private readonly TodoServices _todoServices;

        public TodoController(TodoServices todoServices)
        {
            _todoServices = todoServices;
        }

        [HttpGet]
        public IActionResult GetAllTodo()
        {
            var todos = _todoServices.GetAllTodo();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public IActionResult GetTodoById(Guid Id)
        {
            var todo = _todoServices.GetTodoById(Id);
            return todo == null ? NotFound() : Ok(todo);
        }

        [HttpPost]
        public IActionResult AddTodo([FromBody] Todo todo)
        {
            if (todo == null)
            {
                return BadRequest();
            }
            var newTodo = _todoServices.AddTodo(todo);
            return CreatedAtAction(nameof(GetTodoById), new { id = newTodo.Id }, newTodo);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateTodo(Guid Id, [FromBody] Todo todo)
        {
            if (todo == null)
            {
                return BadRequest();
            }
            var updatedTodo = _todoServices.UpdateTodo(Id, todo);
            return updatedTodo == null ? NotFound() : Ok(updatedTodo);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteTodo(Guid Id)
        {
            var isDeleted = _todoServices.DeleteTodo(Id);
            return isDeleted ? NoContent() : NotFound();

        }
    }
}

