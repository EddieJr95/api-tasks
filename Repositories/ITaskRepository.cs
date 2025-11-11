namespace MyNewApp.Repositories
{
    public interface ITaskRepository
    {
        Task<Entities.Task> AddAsync(Entities.Task task);
        Task<List<Entities.Task>> GetAllAsync(string? status, string? taskOwner, DateTime? dueDate);
        Task<Entities.Task> GetByIdAsync(int id);
      
        Task<Entities.Task> UpdateAsync(Entities.Task task);
        Task<bool> DeleteAsync(int id);
    }

}
