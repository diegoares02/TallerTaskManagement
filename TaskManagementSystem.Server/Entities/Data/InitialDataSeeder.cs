namespace TaskManagementSystem.Server.Entities.Data
{
    public class InitialDataSeeder
    {
        public static void Seed(AppDbContext context)
        {
            var task = new List<Task> { new Task
                {
                    Title = "Setup Project Structure",
                    Description = "Create the initial project structure and repository.",
                    Status = Status.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdateAt = DateTime.UtcNow.AddDays(7)
                },
                new Task
                {
                    Title = "Implement Authentication",
                    Description = "Add user authentication and authorization.",
                    Status = Status.Pending,
                    CreatedAt = DateTime.UtcNow,
                    UpdateAt = DateTime.UtcNow.AddDays(14)
                },
                new Task
                {
                    Title = "Design Database Schema",
                    Description = "Design and implement the initial database schema.",
                    Status = Status.InProgress,
                    CreatedAt = DateTime.UtcNow,
                    UpdateAt = DateTime.UtcNow.AddDays(10)
                }
            };
            context.Tasks.AddRange(task);
            context.SaveChanges();
        }
    }
}
