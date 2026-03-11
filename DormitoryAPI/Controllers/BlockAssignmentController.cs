using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using DormitoryAPI.DTOs.BlockAssignment;
using DormitoryAPI.Mappings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DormitoryAPI.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
   
    public class BlockAssignmentController : ControllerBase
    {
        private readonly IBlockAssignmentRepository _blockAssignmentRepository;

        public BlockAssignmentController(IBlockAssignmentRepository blockAssignmentRepository)
        {
            _blockAssignmentRepository = blockAssignmentRepository;
        }


      
        [HttpPost("PostAssignment")]
   
        public async Task<IActionResult> PostAssignment([FromBody] BlockAssignmentDTOs assignmentDto)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            if (assignmentDto == null)
            {
                return BadRequest("Assignment object is null.");
            }

            var blockAssignment = new BlockAssignment
            {
                BlockId = assignmentDto.BlockId,
                Gender = assignmentDto.Gender,
                YearOfAssignment = assignmentDto.YearOfAssignment,
                Status = assignmentDto.Status
            };

            try
            {
                await _blockAssignmentRepository.AddBlockAssignmentAsync(blockAssignment);
                return CreatedAtAction(nameof(GetBlockAssignmentById), new { blockId = blockAssignment.BlockId }, blockAssignment.ToBlockAssignmentDTOs());
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while creating the assignment.");
            }
        }



    
        [HttpGet]
      
        public async Task<ActionResult<IEnumerable<BlockAssignmentDTOs>>> GetAllBlockAssignments()
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            var blockAssignments = await _blockAssignmentRepository.GetAllBlockAssignmentsAsync();
            var blockAssignmentDtos = blockAssignments.Select(ba => ba.ToBlockAssignmentDTOs()).ToList();
            return Ok(blockAssignmentDtos);
        }


       
        [HttpGet("{blockId}")]
        public async Task<ActionResult<BlockAssignmentDTOs>> GetBlockAssignmentById(string blockId)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            var blockAssignment = await _blockAssignmentRepository.GetBlockAssignmentByIdAsync(blockId);

            if (blockAssignment == null)
            {
                return NotFound();
            }

            return Ok(blockAssignment.ToBlockAssignmentDTOs());
        }



   
        [HttpPut("{blockId}")]
        public async Task<IActionResult> UpdateBlockAssignment(string blockId, [FromBody] BlockAssignmentDTOs assignmentDto)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            if (assignmentDto == null || blockId != assignmentDto.BlockId)
            {
                return BadRequest("Invalid assignment data.");
            }

            var existingBlockAssignment = await _blockAssignmentRepository.GetBlockAssignmentByIdAsync(blockId);

            if (existingBlockAssignment == null)
            {
                return NotFound();
            }

            existingBlockAssignment.Gender = assignmentDto.Gender;
            existingBlockAssignment.YearOfAssignment = assignmentDto.YearOfAssignment;
            existingBlockAssignment.Status = assignmentDto.Status;

            try
            {
                await _blockAssignmentRepository.UpdateBlockAssignmentAsync(existingBlockAssignment);
                return Ok(existingBlockAssignment.ToBlockAssignmentDTOs());
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while updating the assignment.");
            }
        }


      
        [HttpDelete("{blockId}")]
        public async Task<IActionResult> DeleteBlockAssignment(string blockId)
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            var blockAssignment = await _blockAssignmentRepository.GetBlockAssignmentByIdAsync(blockId);

            if (blockAssignment == null)
            {
                return NotFound();
            }

            try
            {
                await _blockAssignmentRepository.DeleteBlockAssignmentAsync(blockAssignment);
                return NoContent();
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while deleting the assignment.");
            }
        }


     
        [HttpDelete]
        public async Task<IActionResult> DeleteAllBlockAssignments()
        {


            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Return validation errors
            }


            try
            {
                await _blockAssignmentRepository.DeleteAllBlockAssignmentsAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                // Log the exception (ex) as needed
                return StatusCode(500, "An error occurred while deleting all assignments.");
            }
        }
    }
}
