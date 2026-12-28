using Revision_Holistc1_ApI.Data;
using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.Repos.Interfaces;

namespace Revision_Holistc1_ApI.UnitOfWorkk
{
    public class UnitOfWork : IUnitOfWork
    {
        public IGenericRepo<Department> departmentRepo {get;}

        public IStaffRepo staffRepo { get; }

        public IGuestRepo guestRepo { get; }

        public IGenericRepo<Room> roomRepo { get; }

        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context, IGenericRepo<Department> departmentRepo, IStaffRepo staffRepo, IGuestRepo guestRepo, IGenericRepo<Room> roomRepo)
        {
            _context = context;
            this.departmentRepo = departmentRepo;
            this.staffRepo = staffRepo;
            this.guestRepo = guestRepo;
            this.roomRepo = roomRepo;
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
