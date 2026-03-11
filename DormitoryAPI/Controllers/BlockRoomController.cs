using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using DormitoryAPI.DTOs.BlockRoom;
using DormitoryAPI.Mappings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace DormitoryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BlockRoomController : ControllerBase
    {
        private readonly IBlockRoomRepository _blockRoomRepository;

        public BlockRoomController(IBlockRoomRepository blockRoomRepository)
        {
            _blockRoomRepository = blockRoomRepository;
        }


     
        [HttpPost("PostRoom")]
        public async Task<IActionResult> PostRoom([FromBody] BlockRoomDTOs roomDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }  


            if (roomDto == null)
            {
                return BadRequest("Room object is null.");
            }

            var blockRoom = new BlockRoom
            {
                BlockId = roomDto.BlockId,
                RoomNumber = roomDto.RoomNumber,
                Capacity = roomDto.Capacity,
                Remaining = roomDto.Capacity,
                CreatedBy = "User",
                CreatedDate = DateTime.Now,
                UpdatedBy = "User",
                UpdatedDate = DateTime.Now,
                Status = roomDto.Status
            };

            try
            {
                await _blockRoomRepository.AddBlockRoomAsync(blockRoom);
                return CreatedAtAction(nameof(GetBlockRoomByRoomNumber), new { roomNumber = blockRoom.RoomNumber }, blockRoom.ToBlockRoomDTOs());
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while creating the Room.");
            }
        }



      
        [HttpGet]
        public async Task<ActionResult<IEnumerable<BlockRoomDTOs>>> GetAllBlockRooms()
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            var blockRooms = await _blockRoomRepository.GetAllBlockRoomsAsync();
            var blockRoomDtos = blockRooms.Select(br => br.ToBlockRoomDTOs()).ToList();
            return Ok(blockRoomDtos);
        }


   
        [HttpGet("{roomNumber}")]
        public async Task<ActionResult<BlockRoomDTOs>> GetBlockRoomByRoomNumber(string roomNumber)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            var blockRoom = await _blockRoomRepository.GetBlockRoomByRoomNumberAsync(roomNumber);

            if (blockRoom == null)
            {
                return NotFound();
            }

            return Ok(blockRoom.ToBlockRoomDTOs());
        }



    
        [HttpPut("{roomNumber}")]
        public async Task<IActionResult> UpdateBlockRoom(string roomNumber, [FromBody] BlockRoomDTOs roomDto)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            if (roomDto == null || roomNumber != roomDto.RoomNumber)
            {
                return BadRequest("Invalid room data.");
            }

            var existingBlockRoom = await _blockRoomRepository.GetBlockRoomByRoomNumberAsync(roomNumber);

            if (existingBlockRoom == null)
            {
                return NotFound();
            }

            existingBlockRoom.BlockId = roomDto.BlockId;
            existingBlockRoom.Capacity = roomDto.Capacity;
            existingBlockRoom.Status = roomDto.Status;
            existingBlockRoom.UpdatedBy = "User";
            existingBlockRoom.UpdatedDate = DateTime.Now;

            try
            {
                await _blockRoomRepository.UpdateBlockRoomAsync(existingBlockRoom);
                return Ok(existingBlockRoom.ToBlockRoomDTOs());
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while updating the Room.");
            }
        }


     
        [HttpDelete("{roomNumber}")]
        public async Task<IActionResult> DeleteBlockRoom(string roomNumber)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            var blockRoom = await _blockRoomRepository.GetBlockRoomByRoomNumberAsync(roomNumber);

            if (blockRoom == null)
            {
                return NotFound();
            }

            try
            {
                await _blockRoomRepository.DeleteBlockRoomAsync(blockRoom);
                return NoContent();
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while deleting the Room.");
            }
        }


    
        [HttpDelete]
        public async Task<IActionResult> DeleteAllBlockRooms()
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            try
            {
                await _blockRoomRepository.DeleteAllBlockRoomsAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while deleting all rooms.");
            }
        }
    }
}
