using JWT_Json_Auth.Models;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace JWT_Json_Auth.Services
{
    public class TaskService : ITaskService
    {
        private readonly ConcurrentDictionary<int, TaskItem> _store = new();
        private int _nextId = 0;

        public IEnumerable<TaskItem> GetAll() => _store.Values.OrderBy(t => t.Id);

        public TaskItem? Get(int id) =>
            _store.TryGetValue(id, out var item) ? item : null;

        public TaskItem Create(TaskItem item)
        {
            var id = Interlocked.Increment(ref _nextId);
            item.Id = id;
            _store[id] = item;
            return item;
        }

        public bool Update(int id, TaskItem item)
        {
            if (!_store.ContainsKey(id)) return false;
            item.Id = id;
            _store[id] = item;
            return true;
        }

        public bool Delete(int id) =>
            _store.TryRemove(id, out _);
    }
}
