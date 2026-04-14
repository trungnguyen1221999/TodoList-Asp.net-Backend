using LA2.Interfaces;
using LA2.Models;
using System.Linq;
public class TodoRepository : IRepository
{
    private readonly List<Todo> _todos = new List<Todo>();
    public IEnumerable<Todo> GetAllTodos()
    {
        return _todos;
    }

    public Todo? GetTodoById(Guid id)
    {
        return _todos.FirstOrDefault(t => t.Id == id);
    }

    public Todo AddTodo(Todo newTodo)
    {   newTodo.Id = Guid.NewGuid();
        newTodo.CreatedDate = DateTime.UtcNow;
        _todos.Add(newTodo);
        return newTodo;
    }

    public Todo? UpdateTodo(Guid id, Todo updatedTodo)
    {
        var existingTodo = GetTodoById(id);
        if (existingTodo == null) return null;
        existingTodo.Title = updatedTodo.Title;
        existingTodo.Description = updatedTodo.Description;
        existingTodo.IsCompleted = updatedTodo.IsCompleted;
        return existingTodo;
    }

    public bool DeleteTodo(Guid id)
    {
        var todoToDelete = GetTodoById(id);
        if (todoToDelete == null) return false;
        _todos.Remove(todoToDelete);
        return true;
    }
}
