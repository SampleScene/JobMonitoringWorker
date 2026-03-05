using System.Text;
using System.Text.Json;
using System.Text.Encodings.Web;
using JobMonitoringWorker.Domain;
using JobMonitoringWorker.Data;

namespace JobMonitoringWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly HttpClient _httpClient;
        private readonly AppDbContext _appDbContext;

        public Worker(ILogger<Worker> logger, IHttpClientFactory httpClientFactory, AppDbContext context)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
            _appDbContext = context;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            try
            {
                _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("JobMonitoringWorkerApp");
                var query = Uri.EscapeDataString("C# developer");
                var url = $"https://api.hh.ru/vacancies?text={query}&per_page=10&area=1";

                var response = await _httpClient.GetAsync(url, stoppingToken);
                response.EnsureSuccessStatusCode();
                var content = await response.Content.ReadAsStringAsync(stoppingToken);

                using var doc = JsonDocument.Parse(content);
                Console.OutputEncoding = Encoding.UTF8;

                var vacancyResponse = JsonSerializer.Deserialize<VacancyResponse>(content);
                if (vacancyResponse?.Items != null)
                {
                    foreach (var vacancy in vacancyResponse.Items)
                    {
                        var salaryText = "Не указана";

                        if(vacancy.Salary != null)
                            salaryText = $"{vacancy.Salary.From - vacancy.Salary.To}";

                        _logger.LogInformation("ID: {id} \n Название: {name} \nЗП: {salary} \nСсылка: {url} \n-------------------,",
                            vacancy.Id,
                            vacancy.Name,
                            salaryText,
                            vacancy.AlternateUrl);
                    }
                }

            }
            catch (Exception ex)
            {
                 Console.WriteLine(ex.ToString());
                _logger.LogError(ex, "Error while calling HH API");
            }

            await Task.Delay(Timeout.Infinite, stoppingToken);
        }
    }
}
