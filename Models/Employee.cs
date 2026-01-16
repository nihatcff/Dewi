using Dewi.Models.Common;

namespace Dewi.Models
{
    public class Employee : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public int ProfessionId { get; set; }
        public Profession Profession { get; set; } = null!;
    }
}
