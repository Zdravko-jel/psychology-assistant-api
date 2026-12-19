using Microsoft.AspNetCore.Mvc;
using PsychologyAssistant.DTOs.Appointment;
using PsychologyAssistant.Interfaces;
using PsychologyAssistant.Repositories;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace PsychologyAssistant.Controllers
{
    [Route("api/appointments")]
    [ApiController]
    [Authorize]
    public class AppointmentController : ControllerBase
    {
        private readonly IAppointmentRepo _appointmentRepo;
        private string? CurrentUserId => User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        public AppointmentController(IAppointmentRepo appointmentRepo)
        {
            _appointmentRepo = appointmentRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var appointments = await _appointmentRepo.GetAllAsync(CurrentUserId);
            return Ok(appointments);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var appointment = await _appointmentRepo.GetOneAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }
            return Ok(appointment);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] CreateAppointmentDto appointment)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var createdAppointment = await _appointmentRepo.CreateAsync(appointment);
            return CreatedAtAction(nameof(GetOne), new { id = createdAppointment.Id }, createdAppointment);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAppointmentDto appointmentDto)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var updatedAppointment = await _appointmentRepo.UpdateAsync(id, appointmentDto);
            if (updatedAppointment == null)
            {
                return NotFound();
            }
            return Ok(updatedAppointment);
        }

        [HttpPut("addnote/{id}")]
        public async Task<IActionResult> AddNote(int id, [FromBody] AddNoteDto noteDto)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var result = await _appointmentRepo.AddNote(id, noteDto);
            if (!result)
            {
                return NotFound();
            }
            return NoContent();
        }
    }
}
