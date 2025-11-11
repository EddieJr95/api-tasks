using MyNewApp.DTOs.Requests;
using MyNewApp.Repositories;
using MyNewApp.DTOs.Responses;

namespace MyNewApp.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public async Task<TaskResponseDTO> CreateTask(TaskCreateRequestDTO dto)
        {

            var task = new Entities.Task
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate = dto.DueDate,
                Status = dto.Status,
                TaskOwner = dto.TaskOwner,
            };

            await _repository.AddAsync(task);

            return new TaskResponseDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                CreatedDate = task.CreatedDate,
                DueDate = task.DueDate,
                Status = task.Status,
                TaskOwner = task.TaskOwner,

            };

        }
        public async Task<List<TaskResponseDTO>> FindAllTasks(string? status, string? taskOwner, DateTime? dueDate)
        {

            var tasks = await _repository.GetAllAsync(status, taskOwner, dueDate);
            var tasksDtos = tasks.Select(t => new TaskResponseDTO
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                CreatedDate = t.CreatedDate,
                DueDate = t.DueDate,
                Status = t.Status,
                TaskOwner = t.TaskOwner
            }).ToList();

            return tasksDtos;
        }

        public async Task<TaskResponseDTO> FindTaskById(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
                return null;
            return new TaskResponseDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                CreatedDate = task.CreatedDate,
                DueDate = task.DueDate,
                Status = task.Status,
                TaskOwner = task.TaskOwner,

            };
        }

        public async Task<TaskResponseDTO> UpdateTask(int id, TaskUpdateRequestDTO dto)
        {
            var task = await _repository.GetByIdAsync(id);
            if (task == null)
                return null;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.DueDate = dto.DueDate;
            task.Status = dto.Status;
            task.TaskOwner = dto.TaskOwner;
            task.UpdateDate = DateTime.UtcNow;

            await _repository.UpdateAsync(task);

            return new TaskResponseDTO
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                UpdateDate = task.UpdateDate,
                DueDate = task.DueDate,
                Status = task.Status,
                TaskOwner = task.TaskOwner,

            };

        }
        public async Task<bool> DeleteTask(int id)
        {
            return await _repository.DeleteAsync(id);


        }
    }
}
