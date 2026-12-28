using System.ComponentModel.DataAnnotations;

namespace Revision_Holistc1_ApI.DTOs.Department_DTO
{
    public class CreateDepartmentDTO
    {
        [Required, MaxLength(50)]
        public string Name { get; set; }
        public string? Description { get; set; }
    }
}
