using System.ComponentModel.DataAnnotations;
namespace Api.Models
{
    public class TodoRequest
    {
        public int? Id { get; set; }
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;
        public bool Completed { get; set; }
        public int UserId { get; set; } = 1;

    }
}
