using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Enums;
using TaskIt.Console.Models.Abstract;

namespace TaskIt.Console.Models
{
    public class PriorityTaskItem : TaskItem
    {
        public PriorityTaskItem(string title, DateTime? dueDate, string? description)
            : base(title, dueDate, description, Priority.High)
        {
        }
    }
}
