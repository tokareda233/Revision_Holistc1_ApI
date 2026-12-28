namespace Revision_Holistc1_ApI.Models
{
    public class Guest_Staff
    {
        public int Id { get; set; }
        public int GuestId { get; set; }
        public Guest Guest { get; set; }
        public int StaffId { get; set; }
        public Staff Staff { get; set; }
    }
}
