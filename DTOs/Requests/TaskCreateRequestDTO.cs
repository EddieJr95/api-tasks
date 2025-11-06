using System.ComponentModel.DataAnnotations;

namespace MyNewApp.DTOs.Requests
{
    public class TaskCreateRequestDTO
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime? DueDate { get; set; }
        [Required]
        public Enums.TaskStatus Status { get; set; }

        [Required]
        public string TaskOwner { get; set; } = string.Empty;
    }

}
