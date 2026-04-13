using System;

namespace Layered_Architecture.Models
{
    public class Todo
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        public Todo(Guid _id, string _title, bool _isCompleted, string _description, DateTime _createdDate)
        {
            Id = _id;
            Title = _title;
            IsCompleted = _isCompleted;
            Description = _description;
            CreatedDate = _createdDate;
        }
    }
}