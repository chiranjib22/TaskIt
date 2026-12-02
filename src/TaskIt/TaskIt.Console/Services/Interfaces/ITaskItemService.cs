using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Models;

namespace TaskIt.Console.Services.Interfaces
{
    public interface ITaskItemService
    {
        void AddTask(TaskItem task);
        void UpdateTask(TaskItem task);
        void DeleteTask(Guid taskId);
        TaskItem? GetTaskById(Guid taskId);
        List<TaskItem> GetAllTasks();
    }
}
