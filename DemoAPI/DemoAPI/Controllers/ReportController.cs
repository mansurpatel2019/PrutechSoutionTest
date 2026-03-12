using DemoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DemoAPI.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]

    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        public ReportController(IReportService reportService)
        {
            _reportService = reportService;
        }
        [HttpGet("monthly")]
        public async Task<IActionResult> GetMonthlyReport([FromQuery] int userId, [FromQuery] int month, [FromQuery] int year)
        {
            if(month<1||month>12)
            {
                return BadRequest("Month must be 1 and 12");
            }
           var reoprt=_reportService.GetMonthlyReportAsync(userId, month, year);
            
                return Ok(reoprt);
            
        }
    }
}
