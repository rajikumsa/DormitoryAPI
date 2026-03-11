using Dormitory.Domain.Models;
using static Dormitory.Domain.Data.Enumirator;
namespace Dormitory.Domain.Interfaces;
public interface IRoomAssignmentRepository
{
    Task<List<RoomAssignment>> AssignRoomsAsync(string department, Seniority seniority);
    Task<IEnumerable<RoomAssignment>> GetAllAssignmentsAsync();
    Task DeleteAllAssignmentsAsync();

    // New methods for filtering
    Task<IEnumerable<RoomAssignment>> GetAssignmentsByDepartmentAsync(string department);
    Task<IEnumerable<RoomAssignment>> GetAssignmentsByGenderAsync(Gender gender);
    Task<IEnumerable<RoomAssignment>> GetAssignmentsByBlockAndRoomAsync(string blockId, string roomNumber);
    Task<IEnumerable<RoomAssignment>> GetAssignmentsByBlockStatusAsync(Status blockStatus);
    Task<IEnumerable<RoomAssignment>> GetAssignmentsByRoomStatusAsync(Status roomStatus);
}
