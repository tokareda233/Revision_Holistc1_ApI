using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Revision_Holistc1_ApI.DTOs.Department_DTO;
using Revision_Holistc1_ApI.DTOs.Staff_DTO;
using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.UnitOfWorkk;

namespace Revision_Holistc1_ApI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public StaffController(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var staff = await _unit.staffRepo.GetAllAsync();
            var staffs = staff.Select(s => new
            {
                Id = s.Id,
                Name = s.Name,
                Email=s.Email,
                phone=s.Phone,
                DepartmentId = s.DepartmentId,
            });
            return Ok(staffs);
        }

        [HttpPost]
        public async Task<IActionResult> Add(CreateStaffDTO dto)
        {
            if (dto == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            var department =await _unit.departmentRepo.GetByIdAsync(dto.DepartmentId);
            if(department == null)
            {
                return BadRequest("Department not found");
            }
            var staff = _mapper.Map<Staff>(dto);
            _unit.staffRepo.Add(staff);
            _unit.Save();
            return Ok();
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var staff = await _unit.staffRepo.GetByIDWithDep(id);
            if (staff == null)
            {
                return NotFound();
            }
            var staffDto = new
            {
                Id = staff.Id,
                Name = staff.Name,
                Email = staff.Email,
                Phone = staff.Phone,
                DepartmentId = staff.DepartmentId,
                DepartmentName = staff.Department?.Name
            };
            return Ok(staffDto);
        }
    }
}
