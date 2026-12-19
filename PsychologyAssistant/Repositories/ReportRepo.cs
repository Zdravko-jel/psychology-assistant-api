using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PsychologyAssistant.Data;
using PsychologyAssistant.DTOs.Report;
using PsychologyAssistant.Interfaces;
using PsychologyAssistant.Mappers;
using PsychologyAssistant.Models;

namespace PsychologyAssistant.Repositories
{
    public class ReportRepo : IReportRepo
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<User> _manager;
        private readonly IPdfCreator _pdfCreator;

        public ReportRepo(ApplicationDbContext context, UserManager<User> manager, IPdfCreator pdfCreator)
        {
            _context = context;
            _manager = manager;
            _pdfCreator = pdfCreator;   
        }

        public async Task<ReportDto> Create(string userId)
        {
            var user = await _manager.FindByIdAsync(userId);
            if (user == null)
                return null;

            var currentMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var periodStart = currentMonth.AddMonths(-1);
            var periodEnd = currentMonth;

            var patients = await _context.Patients
                .Where(x =>
                    x.Creator.Id == userId &&
                    x.CreatedAt >= periodStart &&
                    x.CreatedAt < periodEnd)
                .ToListAsync();
            var diagnoses = await _context.PatientFiles
                .Where(x =>
                    x.User.Id == userId &&
                    x.DiagnosisAdded.HasValue &&
                    x.DiagnosisAdded >= periodStart &&
                    x.DiagnosisAdded < periodEnd)
                .ToListAsync();
            var closedFiles = await _context.PatientFiles
                .Where(x =>
                    x.User.Id == userId &&
                    x.ClosedOn.HasValue &&
                    x.ClosedOn >= periodStart &&
                    x.ClosedOn < periodEnd)
                .ToListAsync();
            var sessions = await _context.Sessions
                .Where(x =>
                    x.User.Id == userId &&
                    x.BeginDateTime >= periodStart &&
                    x.BeginDateTime < periodEnd)
                .ToListAsync();

            var report = await _pdfCreator.CreatePdf(user, patients, diagnoses, sessions, closedFiles, periodStart, periodEnd);

            if (report == null)
                return null;

            await _context.Reports.AddAsync(report);
            await _context.SaveChangesAsync();

            return report.ToReportDto();
        }
        public async Task<List<ReportDto>> GetAllForUser(string userId)
        {
            return await _context.Reports.Where(x=>x.UserId == userId).Select(x => x.ToReportDto()).ToListAsync();
        }

        public async Task<MonthlyReport> GetById(int id, string userId)
        {
            var document = await _context.Reports.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (document == null)
                return null;

            return document;
        }
    }
}
