using JobMonitoringWorker;
using JobMonitoringWorker.Data;
using JobMonitoringWorker.Repository;
using Microsoft.EntityFrameworkCore;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql("Host=localhost;Port=5432;Database=jobmonitor;Username=postgres;Password=0988"));
builder.Services.AddScoped<VacancyRepository>();


var host = builder.Build();
host.Run();
