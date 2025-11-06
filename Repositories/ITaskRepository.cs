namespace MyNewApp.Repositories
{
    public interface ITaskRepository
    {
        Task<Entities.Task> AddAsync(Entities.Task task);
        Task<List<Entities.Task>> GetAllAsync();
        Task<Entities.Task> GetByIdAsync(int id);
        Task<List<Entities.Task>> GetByStatusAsync(Enums.TaskStatus status);
        Task<List<Entities.Task>> GetByTaskOwnerAsync(string taskOwner);
        Task<List<Entities.Task>> GetTaskByDueDateAsync(DateTime dueDate);
        Task<Entities.Task> UpdateAsync(Entities.Task task);
        Task<bool> DeleteAsync(int id);
    }

}
