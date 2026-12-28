using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Revision_Holistc1_ApI.DTOs.Guest_DTO
{
    public class CraeteGuestDTO
    {
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [ EmailAddress]
        public string Email { get; set; }
        public string? RoomNumber { get; set; }
        [ MaxLength(50)]
        public string? Type { get; set; }
        public List<int> StaffIds { get; set; }

    }
}
