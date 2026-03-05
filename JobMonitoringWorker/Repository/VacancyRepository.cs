using JobMonitoringWorker.Data;
using JobMonitoringWorker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobMonitoringWorker.Repository
{
    public class VacancyRepository
    {
        private readonly AppDbContext _context;

        public VacancyRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistAsync(string id)
        {
            return await _context.Vacancies.AnyAsync(v => v.Id == id);
        }

        public async Task AddAsync(SeenVacancy vacancy)
        {
            _context.Vacancies.Add(vacancy);
            await _context.SaveChangesAsync();
        }
    }
}
