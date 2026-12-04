using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using TaskIt.Console.Enums;
using TaskIt.Console.Models;
using TaskIt.Console.Models.Abstract;
using TaskIt.Console.Repositories.Interfaces;

namespace TaskIt.Console.Repositories
{
    public class TaskItemRepository : ITaskItemRepository
    {
        private readonly List<TaskItem> _tasks = new();
        public int Count
        {
            get
            {
                return _tasks.Count;
            }
        }

        public void Create(string title, DateTime? dueDate, string? description, Priority priority)
        {
            TaskItem newTask = new RegularTaskItem(title, dueDate, description, priority);
            _tasks.Add(newTask);
        }

        public void Delete(Guid taskId)
        {
            var task = _tasks.Find(t => t.Id == taskId);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }

        public List<TaskItem> GetAll()
        {
            IReadOnlyList<TaskItem> readOnlyTasks = _tasks.AsReadOnly();
            return new List<TaskItem>(readOnlyTasks);
        }

        public TaskItem? GetById(Guid taskId)
        {
            return _tasks.Find(t => t.Id == taskId);
        }

        public void Update(TaskItem task)
        {
            var existingTask = _tasks.Find(t => t.Id == task.Id);
            if (existingTask != null)
            {
                existingTask.ChangeTitle(task.Title);
                existingTask.Description = task.Description;
                existingTask.DueDate = task.DueDate;
                existingTask.UpdateAt = DateTime.Now;   
                existingTask.ChangePriority(task.Priority);
                existingTask.ChangeStatus(task.Status);
            }
        }
    }
}
