using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Enums;
using TaskIt.Console.Models.Abstract;

namespace TaskIt.Console.Services.Interfaces
{
    public interface ITaskItemService
    {
        void CreateTask(string title);
        void CreateTask(string title, DateTime DueDate);    
        void CreateTask(string title, DateTime DueDate, string Description);
        void CreateTask(string title, DateTime DueDate, string Description, Priority priority);
        void UpdateTask(TaskItem task);
        void DeleteTask(Guid taskId);
        TaskItem? GetTaskById(Guid taskId);
        List<TaskItem> GetAllTasks();
    }
}
