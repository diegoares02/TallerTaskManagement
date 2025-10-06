namespace TaskManagementSystem.Server.Entities
{
    public enum Status
    {
        Pending,
        InProgress,
        Completed
    }
    public class Task
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public Status Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdateAt { get; set; }
    }
}
