using System.Reflection.Metadata.Ecma335;
using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Revision_Holistc1_ApI.DTOs.Guest_DTO;
using Revision_Holistc1_ApI.DTOs.Staff_DTO;
using Revision_Holistc1_ApI.Models;
using Revision_Holistc1_ApI.UnitOfWorkk;

namespace Revision_Holistc1_ApI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GuestController : ControllerBase
    {
        private readonly IUnitOfWork _unit;
        private readonly IMapper _mapper;

        public GuestController(IUnitOfWork unit, IMapper mapper)
        {
            _unit = unit;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var guest = await _unit.guestRepo.GetAllWithStaffandRoom();
            var guests = guest.Select(s => new
            {
                Id = s.Id,
                Name = s.Name,
                Email = s.Email,
                RoomId = s.Room.Id,
                RoomNumber = s.Room.RoomNumber != null ? s.Room.RoomNumber : null,
                RoomType = s.Room.Type != null ? s.Room.Type : null,

                Staff = s.Guest_Staffs.Select(gs => new
                {
                    StaffId = gs.Staff.Id,
                    StaffName = gs.Staff.Name,
                    StaffEmail = gs.Staff.Email,
                    StaffPhone = gs.Staff.Phone,
                    StaffDepartmentId = gs.Staff.DepartmentId
                }).ToList()

            });
            return Ok(guests);
        }
        [HttpGet("Room")]
        public async Task<IActionResult> GetAllRooms()
        {
            var rooms = await _unit.roomRepo.GetAllAsync();
            var roomList = rooms.Select(r => new
            {
                Id = r.Id,
                RoomNumber = r.RoomNumber,
                Type = r.Type,
                GuestId = r.GuestId
            });
            return Ok(roomList);
        }

        [HttpPost]
        public IActionResult Add(CraeteGuestDTO dto)
        {
            if (dto == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            var guest = new Guest
            {
                Name = dto.Name,
                Email = dto.Email,
                Guest_Staffs = dto.StaffIds.Select(staffId => new Guest_Staff
                {
                    StaffId = staffId,


                }).ToList(),


                Room = dto.RoomNumber != null ? new Room
                {
                    RoomNumber = dto.RoomNumber,
                    Type = dto.Type
                } : null


            };
            _unit.guestRepo.Add(guest);
            _unit.Save();
            //var Room = new Room
            //{
            //    RoomNumber = dto.RoomNumber,
            //    Type = dto.Type,
            //    GuestId = guest.Id,
            //};

            //_unit.roomRepo.Add(Room);
            //_unit.Save();




            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var guest = await _unit.guestRepo.GetByIdWithStaffandRoom(id);
            if (guest == null)
            {
                return NotFound();
            }
            _unit.guestRepo.Delete(guest);
            _unit.Save();
            return Ok();
        }

        [HttpPut]

        public async Task<IActionResult> Update(int id, CraeteGuestDTO dto)
        {
            if (dto == null || !ModelState.IsValid)
            {
                return BadRequest();
            }
            var guest = await _unit.guestRepo.GetByIdWithStaffandRoom(id);
            if (guest == null)
            {
                return NotFound();
            }
            guest.Name = dto.Name;
            guest.Email = dto.Email;

            guest.Guest_Staffs.Clear();
            foreach (var staffId in dto.StaffIds)
            {
                guest.Guest_Staffs.Add(new Guest_Staff
                {
                    StaffId = staffId,
                    GuestId = guest.Id
                });
            }
            guest.Room.RoomNumber = dto.RoomNumber;
            guest.Room.Type = dto.Type;


            _unit.guestRepo.Update(guest);
            _unit.Save();
            return Ok();
        }
    }
}
