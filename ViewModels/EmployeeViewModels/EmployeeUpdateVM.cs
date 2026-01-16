using System.ComponentModel.DataAnnotations;

namespace Dewi.ViewModels.EmployeeViewModels
{
    public class EmployeeUpdateVM
    {
        public int Id { get; set; }
        [Required,MaxLength(256),MinLength(3)]
        public string FirstName { get; set; } = string.Empty;
        [Required,MaxLength(256), MinLength(3)]
        public string LastName { get; set; } = string.Empty;
        public IFormFile? Image { get; set; }
        [Required]
        public int ProfessionId { get; set; }
    }
}
