using Dormitory.Domain.Data;
using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static Dormitory.Domain.Data.Enumirator;

namespace DormitoryAPI.Repositories
{
    public class RoomAssignmentRepository : IRoomAssignmentRepository
    {
        private readonly DormitoryContext _dbContext;

        public RoomAssignmentRepository(DormitoryContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<RoomAssignment>> AssignRoomsAsync(string department, Seniority seniority)
        {
            if (string.IsNullOrEmpty(department) && seniority == 0)
            {
                throw new ArgumentException("At least one filter (department or seniority) must be provided.");
            }

            var activeBlockAssignments = await _dbContext.BlockAssignments
                .Where(b => b.Status == Status.Active && b.YearOfAssignment == DateTime.Now.Year.ToString())
                .ToListAsync();

            if (!activeBlockAssignments.Any())
            {
                throw new InvalidOperationException("No active block assignments found for the current year.");
            }

            var availableRooms = await _dbContext.BlockRooms
                .Where(r => r.Status == Status.Active && r.Remaining > 0)
                .ToListAsync();

            if (!availableRooms.Any())
            {
                throw new InvalidOperationException("No available rooms found.");
            }

            var studentsQuery = _dbContext.Students.AsQueryable();

            if (!string.IsNullOrEmpty(department))
            {
                studentsQuery = studentsQuery.Where(s => s.Department == department);
            }

            if (seniority != 0)
            {
                studentsQuery = studentsQuery.Where(s => s.Seniority == seniority);
            }

            var students = await studentsQuery.ToListAsync();

            if (!students.Any())
            {
                throw new InvalidOperationException($"No students found for the specified filters.");
            }

            var assignments = new List<RoomAssignment>();
            var assignedStudentIds = new HashSet<string>();

            foreach (var student in students)
            {
                if (assignedStudentIds.Contains(student.StudentId))
                    continue;

                var room = availableRooms.FirstOrDefault(r => r.Remaining > 0);

                if (room != null)
                {
                    var assignment = new RoomAssignment
                    {
                        StudentId = student.StudentId,
                        BlockRoomId = room.Id,
                        Name = student.Name,
                        AssignmentDate = DateTime.Now,
                        BlockId = room.BlockId
                    };

                    assignments.Add(assignment);
                    assignedStudentIds.Add(student.StudentId);

                    room.Remaining -= 1;
                    if (room.Remaining == 0)
                    {
                        room.Status = Status.Inactive;
                    }

                    _dbContext.BlockRooms.Update(room);
                }
            }

            await _dbContext.RoomAssignments.AddRangeAsync(assignments);
            await _dbContext.SaveChangesAsync();

            return assignments;
        }




        public async Task<IEnumerable<RoomAssignment>> GetAllAssignmentsAsync()
        {
            return await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .ToListAsync();
        }

        public async Task AssignRoomsAsync(IEnumerable<RoomAssignment> roomAssignments)
        {
            _dbContext.RoomAssignments.AddRange(roomAssignments);
            await _dbContext.SaveChangesAsync();
        }




        public async Task<IEnumerable<RoomAssignment>> GetAssignmentsByDepartmentAsync(string department)
        {
            return await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .Where(ra => ra.Student.Department == department)
                .ToListAsync();
        }

        public async Task<IEnumerable<RoomAssignment>> GetAssignmentsByGenderAsync(Gender gender)
        {
            return await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .Where(ra => ra.Student.Gender == gender)
                .ToListAsync();
        }

        public async Task<IEnumerable<RoomAssignment>> GetAssignmentsByBlockAndRoomAsync(string blockId, string roomNumber)
        {
            return await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .Where(ra => ra.BlockRoom.BlockId == blockId && ra.BlockRoom.RoomNumber == roomNumber)
                .ToListAsync();
        }


        public async Task<IEnumerable<RoomAssignment>> GetAssignmentsByBlockStatusAsync(Status blockStatus)
        {
            return await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .Where(ra => ra.BlockRoom.Status == blockStatus)
                .ToListAsync();
        }

        public async Task<IEnumerable<RoomAssignment>> GetAssignmentsByRoomStatusAsync(Status roomStatus)
        {
            return await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .Where(ra => ra.BlockRoom.Status == roomStatus)
                .ToListAsync();
        }




        public async Task DeleteAllAssignmentsAsync()
        {
            var assignmentsToDelete = await _dbContext.RoomAssignments
                .Include(ra => ra.BlockRoom)
                .ToListAsync();

            _dbContext.RoomAssignments.RemoveRange(assignmentsToDelete);

            foreach (var assignment in assignmentsToDelete)
            {
                var blockRoom = assignment.BlockRoom;
                blockRoom.Remaining += 1;
                blockRoom.Assigned -= 1;
                blockRoom.UpdatedDate = DateTime.Now;
                blockRoom.UpdatedBy = "User";

                if (blockRoom.Status == Status.Inactive && blockRoom.Remaining > 0)
                {
                    blockRoom.Status = Status.Active;
                }

                _dbContext.BlockRooms.Update(blockRoom);
            }

            await _dbContext.SaveChangesAsync();
        }
    }
}
