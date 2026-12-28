using Revision_Holistc1_ApI.Models;

namespace Revision_Holistc1_ApI.Repos.Interfaces
{
    public interface IGuestRepo:IGenericRepo<Guest>
    {
        Task<List<Guest>> GetAllWithStaffandRoom();
        Task<Guest> GetByIdWithStaffandRoom(int id);
    }
}
