using LA2.Models;

namespace LA2.Interfaces
{
    public interface ITodoService
    {
        IEnumerable<Todo> GetAllTodos();
        Todo? GetTodoById(Guid id);

        Todo AddTodo(Todo newTodo);
        Todo? UpdateTodo(Guid id, Todo updatedTodo);

        bool DeleteTodo(Guid id);
    }
}
