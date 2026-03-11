using Dormitory.Domain.Models;
using DormitoryAPI.DTOs.BlockRoom;

namespace DormitoryAPI.Mappings
{
    public static class BlockRoomExtensions
    {
        public static BlockRoomDTOs ToBlockRoomDTOs(this BlockRoom blockRoomModel)
        {
            return new BlockRoomDTOs
            {
                BlockId = blockRoomModel.BlockId,
                RoomNumber = blockRoomModel.RoomNumber,
                Capacity = blockRoomModel.Capacity,
                Status = blockRoomModel.Status
            };
        }
    }
}
