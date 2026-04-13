using Layered_Architecture.Models;
using System.Collections.Generic;
namespace Layered_Architecture.Interfaces
{
	public interface ITodoService
	{
		IEnumerable<Todo> GetAllTodos();
		Todo? GetTodoById(Guid id);
		Todo AddTodo(Todo todo);
		Todo? UpdateTodo(Todo todo);
		bool DeleteTodo(Guid id);
	}

}
