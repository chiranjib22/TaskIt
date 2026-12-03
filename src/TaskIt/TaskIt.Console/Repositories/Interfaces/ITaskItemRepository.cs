using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Enums;
using TaskIt.Console.Models;

namespace TaskIt.Console.Repositories.Interfaces
{
    public interface ITaskItemRepository
    {
        void Add(string title, DateTime dueDate, string description, Priority priority);
        void Update(TaskItem task);
        void Delete(Guid taskId);
        TaskItem? GetById(Guid taskId);
        List<TaskItem> GetAll();
    }
}
