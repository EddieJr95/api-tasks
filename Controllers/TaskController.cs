using Microsoft.AspNetCore.Mvc;
using MyNewApp.DTOs.Requests;
using MyNewApp.Services;


namespace MyNewApp.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TaskController : ControllerBase
    {
        
        private readonly ITaskService _service;
      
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
        public async Task<IActionResult> FindAllTasks(string? status, string? taskOwner, DateTime? dueDate)
        {
            if (status != null && !Enum.TryParse<Enums.TaskStatus>(status, true, out var statusEnum))
            {
                return BadRequest($"Status inválido: {status}");

            }
            var tasks = await _service.FindAllTasks(status, taskOwner, dueDate);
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
