using System.ComponentModel.DataAnnotations;

namespace TaskTracker.Server.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        [Required, MaxLength(120)]
        public string Title { get; set; } = null!;
        [MaxLength(2000)]
        public string? Description { get; set; }
        public TaskPriority Priority { get; set; } = TaskPriority.Medium;
        public TaskStatus Status { get; set; } = TaskStatus.Pending;
        public DateTime? DueDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string UserId { get; set; } = null!;

        public int? CategoryId { get; set; }
        public Category? Category { get; set; }
    }
}
