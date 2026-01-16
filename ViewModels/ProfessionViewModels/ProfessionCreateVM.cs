using System.ComponentModel.DataAnnotations;

namespace Dewi.ViewModels.ProfessionViewModels
{
    public class ProfessionCreateVM
    {
        [Required,MaxLength(256),MinLength(3)]
        public string Name { get; set; } = string.Empty;
    }
}
