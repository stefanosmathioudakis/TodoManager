using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoManager.Domain.Models;

namespace TodoManager.Infrastructure.Repositories
{
    public class TodoRepository
    {
        private readonly List<TodoItem> _todos;

        public TodoRepository()
        {
            // TODO: initialiseer de lijst
        }

        public List<TodoItem> GetAll()
        {
            return new List<TodoItem>(_todos);
        }

        public TodoItem Get(int id)
        {
            return _todos.Find(todo => todo.Id == id);
        }

        public void Add(TodoItem item)
        {
            // TODO: bepaal het volgende uniek Id
            // TIP: Count + 1
            // TODO: voeg toe aan _todos
        }

        public bool Remove(TodoItem item)
        {
            // TODO: verwijder het item en return true/false
            return true;
          
            return false;


        }
    }
}
