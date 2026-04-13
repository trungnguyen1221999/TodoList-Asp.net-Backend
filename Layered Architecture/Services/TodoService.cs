using Layered_Architecture.Interfaces;
using Layered_Architecture.Models;
using System;
using System.Collections.Generic;

namespace Layered_Architecture.Services
{
    public class TodoService : ITodoService
    {
        private readonly ITodoRepository _repo;

        public TodoService(ITodoRepository repo)
        {
            _repo = repo;
        }

        public IEnumerable<Todo> GetAllTodos()
        {
            return _repo.GetAll();
        }

        public Todo AddTodo(Todo todo)
        {
            todo.Id = Guid.NewGuid();
            _repo.Add(todo);
            return todo;
        }

        public Todo? GetTodoById(Guid id)
        {
            return _repo.GetById(id);
        }

        public Todo? UpdateTodo(Todo todo)
        {
            var existing = _repo.GetById(todo.Id);
            if (existing == null) return null;

            _repo.Update(todo);
            return todo;
        }

        public bool DeleteTodo(Guid id)
        {
            var todo = _repo.GetById(id);
            if (todo == null) return false;

            _repo.Delete(todo);
            return true;
        }
    }
}