using Microsoft.AspNetCore.Mvc;
using PsychologyAssistant.DTOs.Patient;
using PsychologyAssistant.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.IdentityModel.Tokens.Jwt;

namespace PsychologyAssistant.Controllers
{
    [ApiController]
    [Route("api/patients")]
    [Authorize]
    public class PatientController : ControllerBase
    {
        private readonly IPatientRepo _patientRepo;
        private string? CurrentUserId => User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        public PatientController(IPatientRepo patientRepo)
        {
            _patientRepo = patientRepo;
        }
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var patients = await _patientRepo.GetAll();
            return Ok(patients);
        }

        [HttpGet("mine")]
        public async Task<IActionResult> GetMine()
        {
            if(CurrentUserId is not string userId) return Unauthorized();
            return Ok(await _patientRepo.GetAllForUser(userId));
        }

        [HttpGet("byuser/{userId}")]
        public async Task<IActionResult> GetPatientsByUserId([FromRoute]string userId)
        {
            var patients = await _patientRepo.GetAllForUser(userId);
            return Ok(patients);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetPatientById([FromRoute]int id)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var patient = await _patientRepo.GetById(id, CurrentUserId);
            if (patient == null)
            {
                return NotFound();
            }
            return Ok(patient);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreatePatient([FromBody] CreatePatientDto patient)
        {
            if (patient == null)
            {
                return BadRequest();
            }

            if (CurrentUserId is not string userId) return Unauthorized();
            var createdPatient = await _patientRepo.Create(patient, CurrentUserId);
            return CreatedAtAction(nameof(GetPatientById), new { id = createdPatient.Id }, createdPatient);
        }

        [HttpPut("update/{id:int}")]
        public async Task<IActionResult> UpdatePatient([FromRoute]int id, [FromBody] UpdatePatientDto patient)
        {
            if (patient == null)
            {
                return BadRequest();
            }
            if (CurrentUserId is not string userId) return Unauthorized();
            var updatedPatient = await _patientRepo.Update(id, patient, CurrentUserId);
            if (updatedPatient == null)
            {
                return NotFound();
            }
            return Ok(updatedPatient);
        }
    }
}
