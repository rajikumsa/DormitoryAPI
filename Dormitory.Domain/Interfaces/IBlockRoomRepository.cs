using Dormitory.Domain.Models;

namespace Dormitory.Domain.Interfaces
{
    public interface IBlockRoomRepository
    {
        Task<BlockRoom> GetBlockRoomByRoomNumberAsync(string roomNumber);
        Task<IEnumerable<BlockRoom>> GetAllBlockRoomsAsync();
        Task AddBlockRoomAsync(BlockRoom blockRoom);
        Task UpdateBlockRoomAsync(BlockRoom blockRoom);
        Task DeleteBlockRoomAsync(BlockRoom blockRoom);
        Task DeleteAllBlockRoomsAsync();
    }
}
