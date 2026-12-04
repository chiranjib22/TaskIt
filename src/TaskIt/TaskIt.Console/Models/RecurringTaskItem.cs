using TaskIt.Console.Enums;
using TaskIt.Console.Models.Abstract;

namespace TaskIt.Console.Models
{
    public class RecurringTaskItem : TaskItem
    {
        public RecurrenceType Recurrence { get; private set; }
        public int RepeatInterval { get; private set; }
        public DateTime? EndDate { get; private set; }
        public DayOfWeek? RecurrenceDayOfWeek { get; private set; } 
        public RecurringTaskItem(string title, DateTime? dueDate, string? description, Priority priority, 
            RecurrenceType recurrence, int repeatInterval, DateTime? endDate, DayOfWeek? recurrenceDayOfWeek)
            : base(title, dueDate, description, priority)
        {
            Recurrence = recurrence;
            RepeatInterval = repeatInterval;
            EndDate = endDate;
            RecurrenceDayOfWeek = recurrenceDayOfWeek;  
        }

        public new void GetTaskSummary() // need to access through child class reference 
        {
            base.GetTaskSummary();
            System.Console.WriteLine($"Recurrence: {Recurrence}");
            System.Console.WriteLine($"Repeat Interval: {RepeatInterval}");
            System.Console.WriteLine($"End Date: {EndDate?.ToString("yyyy-MM-dd") ?? "N/A"}");
            System.Console.WriteLine($"Recurrence Day of Week: {RecurrenceDayOfWeek?.ToString() ?? "N/A"}");
        }
        
    }
}
