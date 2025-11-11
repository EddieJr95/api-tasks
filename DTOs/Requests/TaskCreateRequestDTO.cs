using System.ComponentModel.DataAnnotations;

namespace MyNewApp.DTOs.Requests
{
    public class TaskCreateRequestDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
        
        public Enums.TaskStatus? Status { get; set; }

        
        public string? TaskOwner { get; set; } = string.Empty;
    }

}
