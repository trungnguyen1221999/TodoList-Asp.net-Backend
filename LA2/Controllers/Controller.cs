using LA2.Interfaces;
using LA2.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;

namespace LA2.Controllers
{
    [ApiController]
    [Route("/api")]
    public class Controller : ControllerBase
    {

        private readonly ITodoService _service;
        public Controller(ITodoService service)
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

        [HttpPut("{id}")]
        public IActionResult Update(Guid id, Todo todo)
        {
            var result = _service.UpdateTodo(id, todo);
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