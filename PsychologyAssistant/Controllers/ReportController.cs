using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsychologyAssistant.DTOs.Report;
using PsychologyAssistant.Interfaces;
using System.Security.Claims;

namespace PsychologyAssistant.Controllers
{
    [ApiController]
    [Route("api/report")]
    [Authorize]
    public class ReportController : ControllerBase
    {
        private readonly IReportRepo _reportRepo;

        public ReportController(IReportRepo reportRepo, IPdfCreator pdfCreator)
        {
            _reportRepo = reportRepo;
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var reports = await _reportRepo.GetAllForUser(userId);

            return Ok(reports);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var report = await _reportRepo.GetById(id, userId);

            if (report == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(report.storedFileName) ||
                !System.IO.File.Exists(report.storedFileName))
                return NotFound();

            var stream = System.IO.File.OpenRead(report.storedFileName);

            return File(stream, "application/pdf", report.FileName);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateReportDto createReportDto)
        {
            var userId = GetCurrentUserId();

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var report = await _reportRepo.Create(userId);

            if (report == null)
                return BadRequest("Report could not be generated.");

            return Ok(report);
        }
    }
}
