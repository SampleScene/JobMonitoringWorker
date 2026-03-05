using System.Text.Json;
using JobMonitoringWorker.Models;
using JobMonitoringWorker.Repository;

namespace JobMonitoringWorker
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly HttpClient _httpClient;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly TimeSpan _checkInterval = TimeSpan.FromHours(1); // Проверка раз в час

        public Worker(ILogger<Worker> logger, IHttpClientFactory httpClientFactory, IServiceScopeFactory scopeFactory)
        {
            _logger = logger;
            _httpClient = httpClientFactory.CreateClient();
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("JobMonitoringWorker запущен. Интервал проверки: {Interval}", _checkInterval);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessVacanciesAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Unhandled error in worker cycle");
                }

                await Task.Delay(TimeSpan.FromMinutes(5), stoppingToken);
            }
        }

        public async Task ProcessVacanciesAsync(CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();
            var repository = scope.ServiceProvider.GetRequiredService<VacancyRepository>();

            try
            {
                var vacancy = await FetcVacancyAsync(stoppingToken);

                if (vacancy == null || !vacancy.Any())
                {
                    _logger.LogWarning("Вакансии не получены");
                    return;
                }

                _logger.LogInformation("Получено вакансий:", vacancy.Count);

                var newVacancy = await CheckVacancyAsync(vacancy, repository, stoppingToken);
                Console.WriteLine("Новых вакансий:   " + newVacancy.Items.Count + "\n \n \n \n \n");

                if (newVacancy?.Items != null)
                {
                    foreach (var vac in newVacancy.Items)
                    {
                        var salaryText = "Не указана";

                        if (vac.Salary != null)
                            salaryText = $"{vac.Salary.From} - {vac.Salary.To}";

                        await repository.AddAsync(new Models.SeenVacancy(vac.Id));
                        _logger.LogInformation("Новые вакансии \n \n \n");
                        _logger.LogInformation("ID: {id} \n Название: {name} \nЗП: {salary} \nСсылка: {url} \n-------------------,",
                            vac.Id,
                            vac.Name,
                            salaryText,
                            vac.AlternateUrl);
                    }
                }
                if (newVacancy.Items == null || newVacancy.Items.Count < 1)
                {
                    Console.WriteLine("Новых вакансий нет" + "\n \n \n \n \n");
                }

            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Ошибка сети при обращении к HH.ru");
                throw;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Ошибка при разборе ответа от HH.ru");
                throw;
            }

        }

        public async Task<List<Vacancy>> FetcVacancyAsync(CancellationToken stoppingToken)
        {

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("JobMonitoringWorker/1.0 (artem-ruban-2004@mail.ru)");
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

            var query = Uri.EscapeDataString("С# Developer");
            var url = $"https://api.hh.ru/vacancies?text={query}&per_page=10&area=1";

            var responce = await _httpClient.GetAsync(url, stoppingToken);

            if (!responce.IsSuccessStatusCode)
            {
                _logger.LogWarning("Статус: {StatusCode}", responce.StatusCode);
                responce.EnsureSuccessStatusCode();
            }

            var content = await responce.Content.ReadAsStringAsync(stoppingToken);

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException("Путой ответ от сайта");
            }

            var vacancyResponce = JsonSerializer.Deserialize<VacancyResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
            });
            _logger.LogInformation(content);

            return vacancyResponce?.Items ?? new List<Vacancy>();
        }

        public async Task<VacancyResponse> CheckVacancyAsync(List<Vacancy> vacancy, VacancyRepository repository, CancellationToken stoppingToken)
        {
            int newVacanciesCount = 0;
            VacancyResponse newVac = new VacancyResponse()
            {
                Items = new List<Vacancy>()
            };

            foreach (var vac in vacancy )
            {
                try
                {
                    bool exist = await repository.ExistAsync(vac.Id);

                    if (!exist)
                    {
                        await repository.AddAsync(new SeenVacancy(vac.Id));
                        newVac.Items.Add(vac);
                        
                        newVacanciesCount++;
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "ошибка при обработке вакансии {VacancyId}", vac.Id);
                }
            }

            if (newVacanciesCount > 0 )
            {
                _logger.LogInformation("Добавлено {Count} новых вакансий в БД", newVacanciesCount);
            }
            else
            {
                _logger.LogDebug("Новых вакансий нет");
            }

            return newVac;
        }
    }
}
