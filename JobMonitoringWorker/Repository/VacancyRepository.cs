using JobMonitoringWorker.Data;
using JobMonitoringWorker.Models;
using Microsoft.EntityFrameworkCore;

namespace JobMonitoringWorker.Repository
{
    public class VacancyRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<Worker> _logger;

        public VacancyRepository(AppDbContext context, ILogger<Worker> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> ExistAsync(string id)
        {
            return await _context.SeenVacancies.AnyAsync(v => v.Id == id);
        }

        public async Task AddAsync(SeenVacancy vacancy)
        {
            try
            {
                
                var existing = await _context.SeenVacancies
                    .FirstOrDefaultAsync(v => v.Id == vacancy.Id);

                if (existing != null)
                {
                    _logger.LogDebug("Вакансия {Id} уже существует в БД", vacancy.Id);
                    return; 
                }

                await _context.SeenVacancies.AddAsync(vacancy);
                await _context.SaveChangesAsync();

                _logger.LogDebug("Вакансия {Id} сохранена в БД", vacancy.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при сохранении вакансии {Id}", vacancy.Id);
                throw;
            }
        }
    }
}
