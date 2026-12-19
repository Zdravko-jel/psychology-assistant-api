namespace PsychologyAssistant.DTOs.Account
{
    public class ProfileDto
    {
        public string? Username { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public DateOnly BirthDate { get; set; }
        public string? Specialization { get; set; }
        public string? Gender { get; set; }
        public string? PhoneNumber { get; set; }
        public string? LicenceNumber { get; set; }
        public string? OfficeAddress { get; set; }
        public TimeOnly? WorkingHoursStart { get; set; }
        public TimeOnly? WorkingHoursEnd { get; set; }
    }
}
