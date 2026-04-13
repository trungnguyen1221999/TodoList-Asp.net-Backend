using Layered_Architecture.Models;
using System;
using System.Collections.Generic;

namespace Layered_Architecture.Interfaces
{
    public interface ITodoRepository
    {
        IEnumerable<Todo> GetAll();
        Todo? GetById(Guid id);
        void Add(Todo todo);
        void Update(Todo todo);
        void Delete(Todo todo);
    }
}