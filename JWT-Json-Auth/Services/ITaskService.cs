using JWT_Json_Auth.Models;
using System.Collections.Generic;

namespace JWT_Json_Auth.Services
{
    public interface ITaskService
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem? Get(int id);
        TaskItem Create(TaskItem item);
        bool Update(int id, TaskItem item);
        bool Delete(int id);
    }
}
