using Microsoft.EntityFrameworkCore;
using Revision_Holistc1_ApI.Data;
using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.Repos.Interfaces;

namespace Revision_Holistc1_ApI.Repos.Implmentations
{
    public class GuestRepo : GenericRepo<Guest>, IGuestRepo
    {
        private readonly AppDbContext _context;
        public GuestRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<List<Guest>> GetAllWithStaffandRoom()
        {
          return await _context.Guests.Include(g => g.Room).Include(g => g.Guest_Staffs).ThenInclude(x=>x.Staff).ToListAsync();
        }

        public async Task<Guest> GetByIdWithStaffandRoom(int id)
        {
          return  await _context.Guests.Include(g => g.Room).Include(g => g.Guest_Staffs).ThenInclude(x => x.Staff).FirstOrDefaultAsync(x=>x.Id==id);
        }
    }
}
