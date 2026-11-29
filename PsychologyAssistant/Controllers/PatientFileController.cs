using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PsychologyAssistant.DTOs.PatientFile;
using PsychologyAssistant.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace PsychologyAssistant.Controllers
{
    [ApiController]
    [Route("api/patientfile")]
    [Authorize]
    public class PatientFileController : ControllerBase
    {
        private readonly IPatientFileRepo _patientFileRepo;

        private string? CurrentUserId => User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        public PatientFileController(IPatientFileRepo patientFileRepo)
        {
            _patientFileRepo = patientFileRepo;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var files = await _patientFileRepo.GetAll();
            if (files == null)
                return BadRequest();
            return Ok(files);
        }

        [HttpGet("bypatient/{id:int}")]
        public async Task<IActionResult> GetByPatient(int id)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var files = await _patientFileRepo.GetAllByPatient(id, userId);
            if (files == null)
                return BadRequest();
            return Ok(files);
        }

        [HttpGet("byuser")]
        public async Task<IActionResult> GetByUser()
        {
            if (CurrentUserId is not string id) return Unauthorized();
            var files = await _patientFileRepo.GetAllByUser(id);
            if (files == null)
                return BadRequest();
            return Ok(files);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOne(int id)
        {
            var files = await _patientFileRepo.GetById(id);
            if (files == null)
                return BadRequest();
            return Ok(files);
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create(CreatePatientFileDto createPatientFile)
        {
            if (CurrentUserId is not string userId) return Unauthorized();
            var file = await _patientFileRepo.Create(createPatientFile, userId);
            if (file == null)
                return BadRequest();
            return Ok(file);
        }

        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _patientFileRepo.Delete(id);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("add/symptom/{id:int}")]
        public async Task<IActionResult> AddSymptomToFile(int id, UpdatePatientFileDto patientFileDto)
        {
            var result = await _patientFileRepo.AddSymptomToFile(id, patientFileDto);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("remove/symptom/{id:int}")]
        public async Task<IActionResult> RemoveSymptomFromFile(int id, UpdatePatientFileDto patientFileDto)
        {
            var result = await _patientFileRepo.RemoveSymptomToFile(id, patientFileDto);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("add/diagnosis/{id:int}")]
        public async Task<IActionResult> AddDiagnosisToFile(int id, UpdatePatientFileDto patientFileDto)
        {
            var result = await _patientFileRepo.AddDiagnosisToFile(id, patientFileDto);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("change/diagnosis/{id:int}")]
        public async Task<IActionResult> ChangeDiagnosis(int id, UpdatePatientFileDto patientFileDto)
        {
            var result = await _patientFileRepo.ChangeDiagnosisToFile(id, patientFileDto);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("add/session/{id:int}")]
        public async Task<IActionResult> AddSessionToFile(int id, UpdatePatientFileDto patientFileDto)
        {
            var result = await _patientFileRepo.AddSessionToFile(id, patientFileDto);
            if (!result)
                return BadRequest();
            return Ok();
        }

        [HttpPut("summary/{id:int}")]
        public async Task<IActionResult> FileSummary(int id, UpdatePatientFileDto patientFileDto)
        {
            var result = await _patientFileRepo.CloseFileAndSummary(id, patientFileDto);
            if (!result)
                return BadRequest();
            return Ok();
        }
    }
}
