using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Models;

namespace TaskIt.Console.Repositories.Interfaces
{
    public interface ITaskItemRepository
    {
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Delete(Guid taskId);
        TaskItem? GetById(Guid taskId);
        List<TaskItem> GetAll();
    }
}
