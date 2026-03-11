using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Dormitory.Domain.Data.Enumirator;

namespace DormitoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RoomAssignmentController : ControllerBase
    {
        private readonly IRoomAssignmentRepository _roomAssignmentRepository;

        public RoomAssignmentController(IRoomAssignmentRepository roomAssignmentRepository)
        {
            _roomAssignmentRepository = roomAssignmentRepository;
        }


      
        [HttpPost("AssignRooms")]
        public async Task<IActionResult> AssignRooms([FromQuery] string department, [FromQuery] Seniority seniority)
        {
            var assignments = await _roomAssignmentRepository.AssignRoomsAsync(department, seniority);
            return new JsonResult(assignments);
        }


      
        [HttpGet]

        public async Task<IActionResult> GetAllAssignments()
        {
            var assignedRooms = await _roomAssignmentRepository.GetAllAssignmentsAsync();
            var result = assignedRooms.Select(ra => new
            {
                ra.StudentId,
                ra.Name,
                RoomNumber = ra.BlockRoom.RoomNumber,
                ra.AssignmentDate,
                ra.BlockRoom.BlockId
            });

            return new JsonResult(result);
        }


      
        [HttpGet("ByDepartment")]
        public async Task<IActionResult> GetAssignmentsByDepartment([FromQuery] string department)
        {
            var assignments = await _roomAssignmentRepository.GetAssignmentsByDepartmentAsync(department);
            return new JsonResult(assignments);
        }

        [Authorize(Roles = "Admin,Manager,User")]
        [HttpGet("ByGender")]
        public async Task<IActionResult> GetAssignmentsByGender([FromQuery] Gender gender)
        {
            var assignments = await _roomAssignmentRepository.GetAssignmentsByGenderAsync(gender);
            return new JsonResult(assignments);
        }

     
        [HttpGet("ByBlockAndRoom")]
        public async Task<IActionResult> GetAssignmentsByBlockAndRoom([FromQuery] string blockId, [FromQuery] string roomNumber)
        {
            var assignments = await _roomAssignmentRepository.GetAssignmentsByBlockAndRoomAsync(blockId, roomNumber);
            return new JsonResult(assignments);
        }


     
        [HttpGet("ByBlockStatus")]
        public async Task<IActionResult> GetAssignmentsByBlockStatus([FromQuery] Status blockStatus)
        {
            var assignments = await _roomAssignmentRepository.GetAssignmentsByBlockStatusAsync(blockStatus);
            return new JsonResult(assignments);
        }

     
        [HttpGet("ByRoomStatus")]
        public async Task<IActionResult> GetAssignmentsByRoomStatus([FromQuery] Status roomStatus)
        {
            var assignments = await _roomAssignmentRepository.GetAssignmentsByRoomStatusAsync(roomStatus);
            return new JsonResult(assignments);
        }



      
        [HttpDelete("DeleteAll")]
        public async Task<IActionResult> DeleteAll()
        {
            await _roomAssignmentRepository.DeleteAllAssignmentsAsync();
            return NoContent();
        }
    }
}
