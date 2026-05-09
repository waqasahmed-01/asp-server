using System.ComponentModel.DataAnnotations;

namespace FirstWebApi.Models
{
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters")]
        public string? Name { get; set; }
    }
}