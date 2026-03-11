using Dormitory.Domain.Data;
using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DormitoryAPI.Repositories
{
    public class BlockAssignmentRepository : IBlockAssignmentRepository
    {
        private readonly DormitoryContext _context;

        public BlockAssignmentRepository(DormitoryContext context)
        {
            _context = context;
        }

        public async Task<BlockAssignment> GetBlockAssignmentByIdAsync(string blockId)
        {
            return await _context.BlockAssignments.FirstOrDefaultAsync(ba => ba.BlockId.ToString() == blockId);
        }

        public async Task<IEnumerable<BlockAssignment>> GetAllBlockAssignmentsAsync()
        {
            return await _context.BlockAssignments.ToListAsync();
        }

        public async Task AddBlockAssignmentAsync(BlockAssignment blockAssignment)
        {
            _context.BlockAssignments.Add(blockAssignment);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBlockAssignmentAsync(BlockAssignment blockAssignment)
        {
            _context.BlockAssignments.Update(blockAssignment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBlockAssignmentAsync(BlockAssignment blockAssignment)
        {
            _context.BlockAssignments.Remove(blockAssignment);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllBlockAssignmentsAsync()
        {
            var blockAssignments = await _context.BlockAssignments.ToListAsync();
            _context.BlockAssignments.RemoveRange(blockAssignments);
            await _context.SaveChangesAsync();
        }
    }
}
