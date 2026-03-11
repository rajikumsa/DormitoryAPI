using Dormitory.Domain.Interfaces;
using Dormitory.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace DormitoryAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly IReportRepository _reportRepository;

        public ReportController(IReportRepository reportRepository)
        {
            _reportRepository = reportRepository;
        }

        [HttpGet("FullReport")]
        public async Task<IActionResult> GetFullReport()
        {
            var report = await _reportRepository.GetFullReportAsync();
            return Ok(report);
        }
    }
}
