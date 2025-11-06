namespace MyNewApp.DTOs.Requests
{
    public class TaskUpdateRequestDTO
    {
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public Enums.TaskStatus Status { get; set; }
        public string TaskOwner { get; set; }
    }
}
