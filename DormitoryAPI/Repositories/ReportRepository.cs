using Dormitory.Domain.Data;
using Dormitory.Domain.Models;
using Dormitory.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DormitoryAPI.Repositories
{
    public class ReportRepository : IReportRepository
    {
        private readonly DormitoryContext _dbContext;

        public ReportRepository(DormitoryContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ReportModel> GetFullReportAsync()
        {
            var reportModel = new ReportModel
            {
                Students = await _dbContext.Students.ToListAsync(),
                RoomAssignments = await _dbContext.RoomAssignments
                    .Include(ra => ra.BlockRoom)
                    .Include(ra => ra.Student)
                    .ToListAsync(),
                BlockRooms = await _dbContext.BlockRooms.ToListAsync(),
                BlockAssignments = await _dbContext.BlockAssignments.ToListAsync()
            };

            return reportModel;
        }
    }
}
