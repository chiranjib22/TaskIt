using TaskIt.Console.Enums;

namespace TaskIt.Console.Models
{
    public class TaskItem
    {
        // Data
        public Guid Id { get; private set; } = Guid.NewGuid();
        private string _title = string.Empty;
        public string Title {
            get
            {
                return _title;
            }
            private set 
            {
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Title cannot be empty");
                _title = value;
            }
        }
        public DateTime CreatedAt { get; private set; } = DateTime.Now;
        public string? Description { get; set; }
        public DateTime? UpdateAt { get; set; }
        private DateTime? _dueDate;
        public DateTime? DueDate
        {
            get{ return _dueDate;}
            set
            {
                if (value > CreatedAt || value == null)
                    _dueDate = value;
                else
                    throw new ArgumentException("Due date must be greater than creation Date");
            }
        }
        public Priority Priority { get; private set; } = Priority.NotApplicable;
        public Status Status { get; private set; } = Status.Pending;

        public TaskItem(string title , DateTime? duedate, string? description = null,  Priority priority = Priority.NotApplicable)
        {
            Title = title;
            DueDate = duedate;
            Description = description;
            this.Priority = priority;
        }

        // Behaviour
        public void Complete()
        {
            if (this.Status == Status.Cancelled) throw new InvalidOperationException("A cancelled task cannot be completed");
            this.Status = Status.Complete;
        }
        public void ChangePriority(Priority priority)
        {
            this.Priority = priority;
        }
        public void ChangeStatus(Status status)
        {
            if (this.Status == Status.Cancelled) throw new InvalidOperationException("A cancelled task cannot be changed");
            this.Status  = status;
        }
        public void ChangeTitle(string title)
        {
            if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Title cannot be empty");
            Title = title;
        }
    }
}