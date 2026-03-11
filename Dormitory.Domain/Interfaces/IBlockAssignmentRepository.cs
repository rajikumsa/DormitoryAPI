using Dormitory.Domain.Models;

namespace Dormitory.Domain.Interfaces
{
    public interface IBlockAssignmentRepository
    {
        Task<BlockAssignment> GetBlockAssignmentByIdAsync(string blockId);
        Task<IEnumerable<BlockAssignment>> GetAllBlockAssignmentsAsync();
        Task AddBlockAssignmentAsync(BlockAssignment blockAssignment);
        Task UpdateBlockAssignmentAsync(BlockAssignment blockAssignment);
        Task DeleteBlockAssignmentAsync(BlockAssignment blockAssignment);
        Task DeleteAllBlockAssignmentsAsync();
    }
}
