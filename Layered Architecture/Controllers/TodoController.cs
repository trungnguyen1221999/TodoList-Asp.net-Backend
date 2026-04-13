using Layered_Architecture.Interfaces;
using Layered_Architecture.Models;
using Microsoft.AspNetCore.Mvc;
using System;

namespace Layered_Architecture.Controllers
{
    [ApiController]
    [Route("api/todo")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _service;

        public TodoController(ITodoService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            return Ok(_service.GetAllTodos());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var todo = _service.GetTodoById(id);
            if (todo == null) return NotFound();
            return Ok(todo);
        }

        [HttpPost]
        public IActionResult Add(Todo todo)
        {
            return Ok(_service.AddTodo(todo));
        }

        [HttpPut]
        public IActionResult Update(Todo todo)
        {
            var result = _service.UpdateTodo(todo);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var result = _service.DeleteTodo(id);
            if (!result) return NotFound();
            return Ok();
        }
    }
}