using System;
using System.Collections.Generic;
using System.Text;
using TaskIt.Console.Enums;
using TaskIt.Console.Models.Abstract;

namespace TaskIt.Console.Models
{
    public class RegularTaskItem : TaskItem 
    {
        public RegularTaskItem(string title, DateTime? dueDate, string? description, Priority priority)
            : base(title, dueDate, description, priority)
        {
        }       
    }
}
