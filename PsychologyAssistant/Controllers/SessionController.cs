using Microsoft.AspNetCore.Mvc;
using PsychologyAssistant.DTOs.Session;
using PsychologyAssistant.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace PsychologyAssistant.Controllers
{
    [ApiController]
    [Route("api/sessions")]
    [Authorize]
    public class SessionController : ControllerBase
    {
        private readonly ISessionRepo _sessionRepo;

        private string? CurrentUserId => User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        public SessionController(ISessionRepo sessionRepo)
        {
            _sessionRepo = sessionRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return Ok(await _sessionRepo.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var session = await _sessionRepo.GetById(id);
            if (session == null)
            {
                return NotFound();
            }
            return Ok(session);
        }

        [HttpGet("patient/{patientId}")]
        public async Task<IActionResult> GetAllForPatient(int patientId)
        {
            var sessions = await _sessionRepo.GetAllForPatient(patientId);
            return Ok(sessions);
        }

        [HttpGet("user")]
        public async Task<IActionResult> GetAllForUser()
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            return Ok(await _sessionRepo.GetAllForUser(CurrentUserId));
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreateSessionDto session)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var createdSession = await _sessionRepo.Create(session, userId);
            return CreatedAtAction(nameof(GetById), new { id = createdSession.Id }, createdSession);
        }

        [HttpPut("update/{id}")]
        public async Task<IActionResult> Update(int id, UpdateSessionDto session)
        {
            var existingSession = await _sessionRepo.GetById(id);
            if (existingSession == null)
            {
                return NotFound();
            }

            if (existingSession.EndDateTime <= DateTime.Now)
            {
                return Conflict(new { message = "Сесията е приключила и повече не може да бъде редактирана." });
            }

            var updatedSession = await _sessionRepo.Update(id, session);
            if (updatedSession == null)
            {
                return NotFound();
            }
            return Ok(updatedSession);
        }

        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _sessionRepo.Delete(id);
            if (!deleted)
            {
                return NotFound();
            }
            return NoContent();
        }

        [HttpPut("addnote/{id}")]
        public async Task<IActionResult> AddNote(int id, SessionNoteDto note)
        {
            var existingSession = await _sessionRepo.GetById(id);
            if (existingSession == null) return NotFound();
            // Бележки не могат да се прикачват към сесия след нейния край.
            if (existingSession.EndDateTime <= DateTime.Now)
                return Conflict(new { message = "Сесията е приключила и повече не могат да се добавят бележки." });

            var updatedSession = await _sessionRepo.AddNote(id, note.NoteId);
            if (!updatedSession)
            {
                return NotFound();
            }
            return Ok(updatedSession);
        }
    }
}
