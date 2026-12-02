using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Models;
using TaskIt.Console.Services.Interfaces;

namespace TaskIt.Console.Services
{
    public class TaskItemService : ITaskItemService
    {
        public void AddTask(TaskItem task)
        {
            throw new NotImplementedException();
        }

        public void DeleteTask(Guid taskId)
        {
            throw new NotImplementedException();
        }

        public List<TaskItem> GetAllTasks()
        {
            throw new NotImplementedException();
        }

        public void UpdateTask(TaskItem task)
        {
            throw new NotImplementedException();
        }

        public TaskItem? GetTaskById(Guid taskId)
        {
            throw new NotImplementedException();
        }
    }
}
