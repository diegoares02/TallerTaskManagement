using Microsoft.AspNetCore.Mvc;
using TaskManagementSystem.Server.Services;

namespace TaskManagementSystem.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;
        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }
        [HttpGet]
        public async Task<ActionResult> GetTasks()
        {
            var tasks = await _taskService.GetTasks();
            return Ok(tasks);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] Entities.Task task)
        {
            var result = await _taskService.CreateTask(task);
            if (result is not null)
            {
                return CreatedAtAction(nameof(GetTasks), new { id = result.Id }, result);
            }
            return BadRequest();
        }

        [HttpPut]
        public async Task<ActionResult> Update([FromBody] Entities.Task task)
        {
            var result = await _taskService.UpdateTask(task);
            if (result is not null)
            {
                return Ok(result);
            }
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            if (!Guid.TryParse(id, out var newId))
            {
                return BadRequest();
            }

            var tasks = await _taskService.GetTasks();
            if (!tasks.Any(t => t.Id == newId))
            {
                return NotFound();
            }

            await _taskService.DeleteTask(newId);
            return NoContent();
        }
    }
}
