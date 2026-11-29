using PsychologyAssistant.DTOs.Patient;

namespace PsychologyAssistant.Interfaces
{
    public interface IPatientRepo
    {
        Task<List<PatientDto>> GetAll();
        Task<List<PatientDto>> GetAllForUser(string userId);
        Task<PatientDto> GetById(int id, string creatorId);
        Task<PatientDto> Create(CreatePatientDto patientDto, string creatorId);
        Task<PatientDto> Update(int id, UpdatePatientDto patientDto, string creatorId);
    }
}
