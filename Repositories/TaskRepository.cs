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

        public async Task<List<Entities.Task>> GetAllAsync(string? status, string? taskOwner, DateTime? dueDate)
        {
            Enum.TryParse<Enums.TaskStatus>(status, true, out var statusEnum);
            
            //Busca Status

            if (status != null && taskOwner == null && !(dueDate.HasValue))
            {
                
                return await _context.Tasks
                .Where(t => t.Status == statusEnum)
                  .ToListAsync();
            }
            //Busca Status&&Responsável
            if (status != null && taskOwner != null && !(dueDate.HasValue))
            {

                return await _context.Tasks
                .Where(t => t.Status == statusEnum && t.TaskOwner.ToLower() == taskOwner.ToLower())
                  .ToListAsync();
            }
            //Busca Status&&Responsável&&DataLimite
            if (status != null && taskOwner != null && dueDate.HasValue)
            {

                return await _context.Tasks
                .Where(t => t.Status == statusEnum && t.TaskOwner.ToLower() == taskOwner.ToLower() && t.DueDate <= dueDate)
                  .ToListAsync();
            }
            //Busca Responsável
            if (status == null && taskOwner != null && !(dueDate.HasValue))
            {

                return await _context.Tasks
                .Where(t => t.TaskOwner.ToLower() == taskOwner.ToLower())
                  .ToListAsync();
            }
            //Busca Responsável&&DataLimite
            if (status == null && taskOwner != null && dueDate.HasValue)
            {

                return await _context.Tasks
                .Where(t => t.TaskOwner.ToLower() == taskOwner.ToLower() && t.DueDate <= dueDate)
                  .ToListAsync();
            }
            //Busca DataLimite
            if (status == null && taskOwner == null && dueDate.HasValue)
            {

                return await _context.Tasks
                .Where(t => t.DueDate <= dueDate)
                  .ToListAsync();
            }


            return await _context.Tasks.ToListAsync();


        }

        public async Task<Entities.Task> GetByIdAsync(int id)
        {
            return await _context.Tasks.FindAsync(id);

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
