using System.ComponentModel.DataAnnotations;
namespace TaskTracker.Server.Models
{
    public class Category
    {
        public int Id { get; set; }
        [MaxLength(60)]
        public string Name { get; set; } = null!;
        public string UserId { get; set; } = null!;
    }
}
