using System.ComponentModel.DataAnnotations;

namespace Revision_Holistc1_ApI.Models
{
    public class Guest
    {
        public int Id { get; set; }
        [Required,MaxLength(100)]
        public string Name { get; set; }
        [Required,EmailAddress]
        public string Email { get; set; }
        public ICollection<Guest_Staff>? Guest_Staffs { get; set; }
        public Room? Room { get; set; }
    }
}
