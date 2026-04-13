using Backend.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Backend.Services
{
    public class TodoServices
    {
        private readonly List<Todo> _todo = new();
        public TodoServices()
        {
            _todo.AddRange(new List<Todo>
        {
            new Todo(Guid.NewGuid(), "Học ASP.NET", "Làm quen với Web API", false, DateTime.Now),
            new Todo(Guid.NewGuid(), "Làm project e-commerce", "Xây dựng backend", false, DateTime.Now),
            new Todo(Guid.NewGuid(), "Fix bug", "Sửa lỗi login", true, DateTime.Now.AddDays(-1)),
            new Todo(Guid.NewGuid(), "Deploy", "Deploy server", false, DateTime.Now.AddHours(-5))
        });
        }

        public IEnumerable<Todo> GetAllTodo()
        {
            return _todo;
        }

        public Todo? GetTodoById(Guid id)
        {
            return _todo.FirstOrDefault(x => x.Id == id);
        }

        public Todo AddTodo(Todo todo)
        {
            if (string.IsNullOrWhiteSpace(todo.Title))
                throw new ArgumentException("Title is required");

            todo.Id = Guid.NewGuid();
            todo.Created = DateTime.Now;

            _todo.Add(todo);
            return todo;
        }

        public Todo? UpdateTodo(Guid id, Todo todo)
        {
            var existing = _todo.FirstOrDefault(x => x.Id == id);
            if (existing == null) return null;

            existing.Title = todo.Title;
            existing.Description = todo.Description;
            existing.IsCompleted = todo.IsCompleted;

            return existing;
        }

        public bool DeleteTodo(Guid id)
        {
            var existing = _todo.FirstOrDefault(x => x.Id == id);
            if (existing == null) return false;

            _todo.Remove(existing);
            return true;
        }
    }

}
