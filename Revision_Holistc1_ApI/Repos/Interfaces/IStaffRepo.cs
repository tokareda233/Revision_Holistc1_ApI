using Revision_Holistc1_ApI.Models;

namespace Revision_Holistc1_ApI.Repos.Interfaces
{
    public interface IStaffRepo:IGenericRepo<Staff>
    {
        Task<Staff> GetByIDWithDep(int id);
    }
}
