using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Enums;
using TaskIt.Console.Models.Abstract;
using TaskIt.Console.Repositories.Interfaces;
using TaskIt.Console.Services.Interfaces;

namespace TaskIt.Console.Services
{
    public class TaskItemService(ITaskItemRepository taskItemRepository) : ITaskItemService
    {
        private readonly ITaskItemRepository _taskItemRepository = taskItemRepository;

        public void CreateTask(string title)
        {
            _taskItemRepository.Create(title, null, null, Priority.NotApplicable);
        }

        public void CreateTask(string title, DateTime DueDate)
        {
            _taskItemRepository.Create(title, DueDate, null, Priority.NotApplicable);
        }

        public void CreateTask(string title, DateTime DueDate, string Description)
        {
            _taskItemRepository.Create(title, DueDate, Description, Priority.NotApplicable);
        }   

        public void CreateTask(string title, DateTime DueDate, string Description, Priority priority)
        {
            _taskItemRepository.Create(title, DueDate, Description, priority);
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
