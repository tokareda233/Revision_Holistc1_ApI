using System.ComponentModel.DataAnnotations;

namespace Revision_Holistc1_ApI.Models
{
    public class Department
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public ICollection<Staff>? Staffs { get; set; }
    }
}
