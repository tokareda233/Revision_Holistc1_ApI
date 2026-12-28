using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.Repos.Interfaces;

namespace Revision_Holistc1_ApI.UnitOfWorkk
{
    public interface IUnitOfWork
    {
        IGenericRepo<Department> departmentRepo { get; }
        IGenericRepo<Room> roomRepo { get; }
        IStaffRepo staffRepo { get; }
        IGuestRepo guestRepo { get; }

        void Save();
    }
}
