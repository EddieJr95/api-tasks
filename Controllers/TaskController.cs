using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyNewApp.Context;
using MyNewApp.DTOs.Requests;
using MyNewApp.DTOs.Responses;
using MyNewApp.Entities;
using MyNewApp.Services;
using System.Threading.Tasks;

namespace MyNewApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        //private readonly TaskDbContext _context;
        private readonly ITaskService _service;
        /*public TaskController(TaskDbContext context)
         {
             _context = context;
         }*/

        public TaskController(ITaskService service)
        {
            _service = service;
        }

        [HttpPost("CreateTask")]
        public async Task<IActionResult> CreateTask([FromBody] TaskCreateRequestDTO dto)
        {
            if (dto == null)
                return BadRequest("Dados inválidos.");

            var createdTask = await _service.CreateTask(dto);
            return Ok(createdTask);

        }
        [HttpGet("FindAllTasks")]
        public async Task<IActionResult> FindAllTasks()
        {

            var tasks = await _service.FindAllTasks();
            if (!tasks.Any())
                return NotFound();
            return Ok(tasks);
        }

        [HttpGet("FindTaskById/{id}")]
        public async Task<IActionResult> FindTaskById(int id)
        {
            var task = await _service.FindTaskById(id);
            if (task == null)

                return NotFound();

            return Ok(task);
        }

        [HttpGet("FindTaskByStatus")]
        public async Task<IActionResult> FindTaskbyStatus(string status)
        {

            if (!Enum.TryParse<Enums.TaskStatus>(status, true, out var statusEnum))
                return BadRequest($"Status inválido: {status}");

            var tasks = await _service.FindTaskByStatus(statusEnum);

            if (!tasks.Any())

                return NotFound();

            return Ok(tasks);
        }

        [HttpGet("FindTaskByTaskOwner")]
        public async Task<IActionResult> FindTaskByTaskOwner(string taskOwner)
        {
            var tasks = await _service.FindTaskByTaskOwner(taskOwner);

            if (!tasks.Any())

                return NotFound();

            return Ok(tasks);
        }

        [HttpGet("FindTaskByDueDate")]
        public async Task<IActionResult> FindTaskByDueDate(DateTime dueDate)
        {
            //var task = await _context.Tasks.Where(x => x.DueDate <= dueDate).ToListAsync();
            var tasks = await _service.FindTaskByDueDate(dueDate);
            if (!tasks.Any())

                return NotFound();

            return Ok(tasks);
        }


        [HttpPut("UpdateTask/{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskUpdateRequestDTO dto)
        {
            var task = await _service.UpdateTask(id, dto);

            if (task == null)

                return NotFound();

            return Ok(task);
        }

        [HttpDelete("DeleteTask/{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {

            var deletedTask = await _service.DeleteTask(id);
            if (!deletedTask)

                return NotFound();

            return NoContent();
        }
    }
}
