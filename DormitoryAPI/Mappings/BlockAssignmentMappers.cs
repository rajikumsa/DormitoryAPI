using Dormitory.Domain.Models;
using DormitoryAPI.DTOs.BlockAssignment;

namespace DormitoryAPI.Mappings
{
    public static class BlockAssignmentExtensions
    {
        public static BlockAssignmentDTOs ToBlockAssignmentDTOs(this BlockAssignment blockAssignment)
        {
            return new BlockAssignmentDTOs
            {
                BlockId = blockAssignment.BlockId,
                Gender = blockAssignment.Gender,
                YearOfAssignment = blockAssignment.YearOfAssignment,
                Status = blockAssignment.Status
            };
        }
    }
}
