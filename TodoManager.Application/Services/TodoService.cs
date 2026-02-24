using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager.Domain.Models;
using TodoManager.Infrastructure.Repositories;

namespace TodoManager.Application.Services
{
    public class TodoService
    {

        private readonly TodoRepository _repository;

        public TodoService()
        {
            // TODO: maak de repository aan
        }

        public List<TodoItem> GetTodos()
        {
            // TODO: return alle todos via repository

            return new List<TodoItem>();
        }
        public void AddTodo(string title, string? description, DateTime dueDate)
        {
            TodoItem todo = new TodoItem(title, description, dueDate);
            _repository.Add(todo);
        }

        public void CompleteTodo(TodoItem todo)
        {
            // TODO: zoek het item in de repository (TIP: `Get(todo.id)`)
            // TODO: roep `MarkAsCompleted()` aan
        }

        public void DeleteTodo(TodoItem todo)
        {
            if (todo.DueDate.Date < DateTime.Today)
            {
                throw new InvalidOperationException("...");
            }

            if (todo.IsCompleted)
            {
                throw new InvalidOperationException("...");
            }

            _repository.Remove(todo);
        }
    }
}
