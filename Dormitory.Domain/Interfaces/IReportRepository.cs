using Dormitory.Domain.Models;
using System.Threading.Tasks;

namespace Dormitory.Domain.Interfaces
{
    public interface IReportRepository
    {
        Task<ReportModel> GetFullReportAsync();
    }
}
