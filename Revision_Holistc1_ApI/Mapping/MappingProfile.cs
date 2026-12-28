using AutoMapper;
using Revision_Holistc1_ApI.DTOs.Department_DTO;
using Revision_Holistc1_ApI.DTOs.Staff_DTO;
using Revision_Holistc1_ApI.Models;

namespace Revision_Holistc1_ApI.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateDepartmentDTO, Department>();

            CreateMap<CreateStaffDTO, Staff>();
        }
    }
}
