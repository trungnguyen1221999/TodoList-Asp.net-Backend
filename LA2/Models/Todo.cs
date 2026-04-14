namespace LA2.Models
{
    public class Todo
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsCompleted { get; set; } = false;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }

        public Todo() { }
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
