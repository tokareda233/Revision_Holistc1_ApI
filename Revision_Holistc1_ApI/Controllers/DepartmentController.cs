using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Revision_Holistc1_ApI.DTOs.Department_DTO;
using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.UnitOfWorkk;

namespace Revision_Holistc1_ApI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public DepartmentController(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var department = await _unit.departmentRepo.GetAllAsync();
            var departments= department.Select(s => new
            {
              Id=  s.Id,
               Name= s.Name,
               Description= s.Description
            });
            return Ok(departments);
        }

        [HttpPost]
        public  IActionResult Add(CreateDepartmentDTO departmentDTO)
        {
            if(departmentDTO == null||!ModelState.IsValid)
            {
                return BadRequest();
            }
            var department = _mapper.Map<Department>(departmentDTO);
            _unit.departmentRepo.Add(department);
            _unit.Save();
            return Ok();
        }
    }
}
