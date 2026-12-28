using Revision_Holistc1_ApI.Models;
using System.ComponentModel.DataAnnotations;

namespace Revision_Holistc1_ApI.DTOs.Staff_DTO
{
    public class CreateStaffDTO
    {
      
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        public string? Phone { get; set; }
        public int DepartmentId { get; set; }
    }
}
