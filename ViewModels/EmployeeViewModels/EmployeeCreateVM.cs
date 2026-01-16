using System.ComponentModel.DataAnnotations;

namespace Dewi.ViewModels.EmployeeViewModels
{
    public class EmployeeCreateVM
    {
        [Required,MaxLength(256),MinLength(3)]
        public string FirstName { get; set; } = string.Empty;
        [Required,MaxLength(256), MinLength(3)]
        public string LastName { get; set; } = string.Empty;
        [Required]
        public IFormFile Image { get; set; } = null!;
        [Required]
        public int ProfessionId { get; set; }
    }
}
