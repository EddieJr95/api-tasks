namespace MyNewApp.DTOs.Responses
{
    public class TaskResponseDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? CreatedDate { get; set; }
        public DateTime? DueDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public Enums.TaskStatus Status { get; set; }
        public string TaskOwner { get; set; } = string.Empty;
    }
}
