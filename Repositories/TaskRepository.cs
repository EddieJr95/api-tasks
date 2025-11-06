using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using MyNewApp.Context;

namespace MyNewApp.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly TaskDbContext _context;

        public TaskRepository(TaskDbContext context)
        {
            _context = context;
        }

        public async Task<Entities.Task> AddAsync(Entities.Task task)
        {

            await _context.Tasks.AddAsync(task);
            await _context.SaveChangesAsync();
            return task;
        }

        public async Task<List<Entities.Task>> GetAllAsync()
        {
            return await _context.Tasks.ToListAsync();

        }

        public async Task<Entities.Task> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);

        }

        public async Task<List<Entities.Task>> GetByStatusAsync(Enums.TaskStatus status)
        {

            return await _context.Tasks
                .Where(t => t.Status == status)
                .ToListAsync();
        }

        public async Task<List<Entities.Task>> GetByTaskOwnerAsync(string taskOwner)
        {
            return await _context.Tasks
               .Where(t => t.TaskOwner.ToLower() == taskOwner.ToLower())
               .ToListAsync();
        }

        public async Task<List<Entities.Task>> GetTaskByDueDateAsync(DateTime dueDate)
        {
            return await _context.Tasks
               .Where(t => t.DueDate <= dueDate)
               .ToListAsync();
        }

        public async Task<Entities.Task> UpdateAsync(Entities.Task task)
        {
            await _context.SaveChangesAsync();
            return task;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var task = await _context.Tasks.FindAsync(id);
            if (task == null)
                return false;
            _context.Tasks.Remove(task);
            _context.SaveChanges();
            return true;

        }
    }
}
