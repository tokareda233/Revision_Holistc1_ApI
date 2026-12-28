using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Revision_Holistc1_ApI.Models
{
    [Index(nameof(RoomNumber), IsUnique = true)]
    public class Room
    {
        public int Id { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required,MaxLength(50)]
        public string Type { get; set; }
        public int ?GuestId { get; set; }
        public Guest? Guest { get; set; }
    }
}
