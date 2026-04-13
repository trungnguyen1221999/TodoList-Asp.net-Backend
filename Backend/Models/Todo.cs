namespace Backend.Models
{
    public class Todo
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime Created { get; set; }

        public Todo(Guid id, string title, string description, bool isCompleted, DateTime created)
        {
            Id = id;
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            Created = created;
        }
    }

}
