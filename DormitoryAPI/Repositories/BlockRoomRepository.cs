using Dormitory.Domain.Data;
using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DormitoryAPI.Repositories
{
    public class BlockRoomRepository : IBlockRoomRepository
    {
        private readonly DormitoryContext _context;

        public BlockRoomRepository(DormitoryContext context)
        {
            _context = context;
        }

        public async Task<BlockRoom> GetBlockRoomByRoomNumberAsync(string roomNumber)
        {
            return await _context.BlockRooms.FirstOrDefaultAsync(br => br.RoomNumber == roomNumber);
        }

        public async Task<IEnumerable<BlockRoom>> GetAllBlockRoomsAsync()
        {
            return await _context.BlockRooms.ToListAsync();
        }

        public async Task AddBlockRoomAsync(BlockRoom blockRoom)
        {
            _context.BlockRooms.Add(blockRoom);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateBlockRoomAsync(BlockRoom blockRoom)
        {
            _context.BlockRooms.Update(blockRoom);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteBlockRoomAsync(BlockRoom blockRoom)
        {
            _context.BlockRooms.Remove(blockRoom);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAllBlockRoomsAsync()
        {
            var blockRooms = await _context.BlockRooms.ToListAsync();
            _context.BlockRooms.RemoveRange(blockRooms);
            await _context.SaveChangesAsync();
        }
    }
}
