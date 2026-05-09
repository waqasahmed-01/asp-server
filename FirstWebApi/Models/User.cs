using System.ComponentModel.DataAnnotations;

namespace FirstWebApi.Models
{
    public class User
    {
        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "Id must be greater than 0")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        public string? Name { get; set; }
    }
}