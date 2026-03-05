using JobMonitoringWorker;
using JobMonitoringWorker.Data;
using Microsoft.EntityFrameworkCore;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddHttpClient();
builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql("Host = localhost; Port = 5432; Database = jobmonitor; Username = postgres; Password = 1488"));

var host = builder.Build();
host.Run();
