using MyNewApp.DTOs.Requests;
using MyNewApp.DTOs.Responses;

namespace MyNewApp.Services
{
    public interface ITaskService
    {
        Task <TaskResponseDTO> CreateTask(TaskCreateRequestDTO dto);
        Task<List<TaskResponseDTO>> FindAllTasks();
        Task<TaskResponseDTO> FindTaskById(int id);
        Task<List<TaskResponseDTO>> FindTaskByStatus(Enums.TaskStatus status);
        Task<List<TaskResponseDTO>> FindTaskByTaskOwner(string taskByTaskOwner);
        Task<List<TaskResponseDTO>> FindTaskByDueDate(DateTime dueDate);
        Task<TaskResponseDTO> UpdateTask(int id, TaskUpdateRequestDTO dto);
        Task<bool> DeleteTask(int id);
    }
}
