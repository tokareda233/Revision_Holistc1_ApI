using Microsoft.EntityFrameworkCore;
using Revision_Holistc1_ApI.Data;
using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.Repos.Interfaces;

namespace Revision_Holistc1_ApI.Repos.Implmentations
{
    public class StaffRepo : GenericRepo<Staff>, IStaffRepo
    {
        private readonly AppDbContext _context;
        public StaffRepo(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Staff> GetByIDWithDep(int id)
        {
            return await _context.Staffs.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);
        }
    }
}
