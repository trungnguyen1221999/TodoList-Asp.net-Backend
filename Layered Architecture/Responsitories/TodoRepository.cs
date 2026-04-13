using Layered_Architecture.Interfaces;
using Layered_Architecture.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Layered_Architecture.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly List<Todo> _todos = new();

        public IEnumerable<Todo> GetAll()
        {
            return _todos;
        }

        public Todo? GetById(Guid id)
        {
            return _todos.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Todo todo)
        {
            _todos.Add(todo);
        }

        public void Update(Todo todo)
        {
            var existing = GetById(todo.Id);
            if (existing == null) return;

            existing.Title = todo.Title;
            existing.Description = todo.Description;
            existing.IsCompleted = todo.IsCompleted;
            existing.CreatedDate = todo.CreatedDate;
        }

        public void Delete(Todo todo)
        {
            _todos.Remove(todo);
        }
    }
}