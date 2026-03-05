using Microsoft.EntityFrameworkCore;
using JobMonitoringWorker.Models;

namespace JobMonitoringWorker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<SeenVacancy> SeenVacancies { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
