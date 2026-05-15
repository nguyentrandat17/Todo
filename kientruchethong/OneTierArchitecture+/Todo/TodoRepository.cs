using Dynamitey;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Todo
{
    public class TodoRepository
    {
        private readonly List<Todo> _todos = new();
        private int _nextId;
        private readonly string _filePath = "todos.txt";

        public TodoRepository()
        {
            LoadFromFile();
        }

        private void LoadFromFile()
        {
            if (!File.Exists(_filePath)) return;
            foreach (var line in File.ReadAllLines(_filePath))
            {
                var item = Todo.FromFileString(line);
                _todos.Add(item);
                if (item.Id >= _nextId)
                    _nextId = item.Id + 1;

            }
        }
        public void SaveToFile()
        {
            File.WriteAllLines(_filePath, _todos.Select(t => t.ToFileString()));
        }
        public List<Todo> GetAll() => _todos.ToList();
        public Todo Add(string title)
        {
            var todo = new Todo
            { Id = _nextId++,
                Title = title,
                IsSuccess = false
            };
            _todos.Add(todo);
            SaveToFile();
            return todo;
        }
        public bool Delete(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null) return false;
            {
                _todos.Remove(todo);
                SaveToFile();
                return true;
            }
            return false;
        }
        public bool Update(int id, string title)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
            {
                todo.Title = title;
                SaveChanges();
                return true;
            }
            return false;
        }

        private void SaveChanges()
        {
            throw new NotImplementedException();
        }
        public bool Toggle(int id)
        {
            var todo = _todos.FirstOrDefault(t => t.Id == id);
            if (todo == null)
                return false;
            { 

             todo.IsSuccess = !todo.IsSuccess;
            SaveChanges();
            return true;
            }
        }
      
    }
}
