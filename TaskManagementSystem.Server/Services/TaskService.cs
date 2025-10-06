using Microsoft.EntityFrameworkCore;
using TaskManagementSystem.Server.Entities;
using Microsoft.Extensions.Logging;

namespace TaskManagementSystem.Server.Services
{
    public interface ITaskService
    {
        Task<List<Entities.Task>> GetTasks();
        Task<Entities.Task?> CreateTask(Entities.Task task);
        Task<Entities.Task?> UpdateTask(Entities.Task task);
        System.Threading.Tasks.Task DeleteTask(Guid id);
    }

    public class TaskService : ITaskService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<TaskService> _logger;

        public TaskService(AppDbContext context, ILogger<TaskService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<Entities.Task>> GetTasks()
        {
            return await _context.Tasks.AsNoTracking().ToListAsync();
        }

        public async Task<Entities.Task?> CreateTask(Entities.Task task)
        {
            try
            {
                await _context.Tasks.AddAsync(task);
                await _context.SaveChangesAsync();
                return task;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating task with Id {TaskId}", task.Id);
                return null;
            }
        }

        public async Task<Entities.Task?> UpdateTask(Entities.Task task)
        {
            var existingTask = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == task.Id);
            if (existingTask == null)
            {
                _logger.LogWarning("Task with Id {TaskId} not found for update.", task.Id);
                return null;
            }

            // Update properties
            existingTask.Title = task.Title;
            existingTask.Description = task.Description;
            existingTask.Status = task.Status;
            existingTask.UpdateAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
                return existingTask;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating task with Id {TaskId}", task.Id);
                return null;
            }
        }

        public async System.Threading.Tasks.Task DeleteTask(Guid id)
        {
            var task = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
            if (task != null)
            {
                _context.Tasks.Remove(task);
                try
                {
                    await _context.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting task with Id {TaskId}", id);
                }
            }
            else
            {
                _logger.LogWarning("Task with Id {TaskId} not found for deletion.", id);
            }
        }
    }
}
