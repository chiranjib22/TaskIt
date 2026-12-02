using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Models;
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

        public void Add(TaskItem task)
        {
            TaskItem newTask = new TaskItem(task.Title, task.DueDate, task.Description, task.priority);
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
            return _tasks;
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
                existingTask.ChangePriority(task.priority);
                existingTask.ChangeStatus(task.status);
            }
        }
    }
}
