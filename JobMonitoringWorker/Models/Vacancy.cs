using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace JobMonitoringWorker.Models
{
    public class VacancyResponse
    {
        [JsonPropertyName("items")]
        public List<Vacancy> Items { get; set; }
    }

    public class Vacancy
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("salary")]
        public Salary Salary { get; set; }

        [JsonPropertyName("alternate_url")]
        public string AlternateUrl { get; set; }
    }

    public class Salary
    {
        [JsonPropertyName("from")]
        public int? From { get; set; }

        [JsonPropertyName("to")]
        public int? To { get; set; }
    }
}
