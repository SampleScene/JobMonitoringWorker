using System.ComponentModel.DataAnnotations;

namespace JobMonitoringWorker.Models
{
    public class SeenVacancy
    {
        [Key]
        public string Id { get; set; }

        public SeenVacancy(string id)
        {
            Id = id;
        }
    }
}
