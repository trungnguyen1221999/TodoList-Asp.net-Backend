using LA2.Interfaces;
namespace LA2.Models
{
    public class TodoService : ITodoService
    {
        private readonly IRepository _todosRepo;

        public TodoService(IRepository todosRepo)
        {
            _todosRepo = todosRepo;
        }

        public IEnumerable<Todo> GetAllTodos()
        {
            return _todosRepo.GetAllTodos();
        }

        public Todo? GetTodoById(Guid id)
        {
            return _todosRepo.GetTodoById(id);
        }

        public Todo AddTodo(Todo newTodo)
        {
            _todosRepo.AddTodo(newTodo);
            return newTodo;
        }

        public Todo? UpdateTodo(Guid id, Todo updatedTodo)
        {
            return _todosRepo.UpdateTodo(id, updatedTodo);
        }

        public bool DeleteTodo(Guid id)
        {
            return _todosRepo.DeleteTodo(id);
        }
    }
}
