using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyNewApp.Context;
using MyNewApp.Entities;

namespace MyNewApp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController : ControllerBase
    {
        private readonly TaskDbContext _context;
        public TaskController(TaskDbContext context)
        {
            _context = context;
        }
        [HttpPost("CreateTask")]
        public IActionResult CreateTask(Entities.Task task)
        {
            _context.Add(task);
            _context.SaveChanges();
            return Ok(task);
        }

        [HttpGet("FindAllTasks")]
        public async Task<IActionResult> FindAllTasks()
        {

            var tasks = await _context.Tasks.ToListAsync();
            return Ok(tasks);
        }
        [HttpGet("FindTaskById/{Id}")]
        public IActionResult FindTaskById(int Id)
        {
            var task = _context.Tasks.Find(Id);
            if (task == null)
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpGet("FindTaskByStatus")]
        public IActionResult FindTaskbyStatus(int status)
        {
            var task = _context.Tasks.Where(x => (int)x.Status == status);
            if (!task.Any())
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpGet("FindTaskByTaskOwner")]
        public IActionResult FindTaskByTaskOwner(string taskOwner)
        {
            var task = _context.Tasks.Where(x => x.TaskOwner.Contains(taskOwner));
            if (!task.Any())
            {
                return NotFound();
            }
            return Ok(task);
        }

        [HttpGet("FindTaskByDueDate")]
        public IActionResult FindTaskByDueTime(DateTime dueDate)
        {
            var task = _context.Tasks.Where(x => x.DueDate <= dueDate).ToList();
            if (!task.Any())
            {
                return NotFound();
            }
            return Ok(task);
        }


        [HttpPut("UpdateTask/{id}")]
        public IActionResult UpdateTask(int id, Entities.Task task)
        {
            var taskBd = _context.Tasks.Find(id);
            if (taskBd == null)
            {
                return NotFound();
            }

            taskBd.Title = task.Title;
            taskBd.Description = task.Description;
            taskBd.UpdateDate = DateTime.UtcNow;
            taskBd.DueDate = task.DueDate;
            taskBd.Status = task.Status;
            taskBd.TaskOwner = task.TaskOwner;
            _context.SaveChanges();
            return Ok(taskBd);
        }

        [HttpDelete("DeleteTask/{id}")]
        public IActionResult DeleteTaskById(int id)
        {
            var taskBd = _context.Tasks.Find(id);
            if (taskBd == null)
            {
                return NotFound();
            }
            _context.Tasks.Remove(taskBd);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
