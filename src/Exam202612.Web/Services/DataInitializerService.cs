using libExam202612.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.IO;

namespace Exam202612.Services;

public class DataInitializerService : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly IWebHostEnvironment _env;

    public DataInitializerService(IServiceProvider serviceProvider, IWebHostEnvironment env)
    {
        _serviceProvider = serviceProvider;
        _env = env;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");

        if (!Directory.Exists(uploadsPath))
        {
            Console.WriteLine($"[DataInitializer] Папка с импортными файлами не найдена: {uploadsPath}");
            return;
        }

        var files = Directory.GetFiles(uploadsPath, "*.csv");
        if (files.Length == 0)
        {
            Console.WriteLine("[DataInitializer] В папке uploads нет CSV-файлов для импорта.");
            return;
        }

        Console.WriteLine($"[DataInitializer] Найдено {files.Length} CSV-файл(а) в папке uploads.");

        try
        {
            using var scope = _serviceProvider.CreateScope();
            var container = scope.ServiceProvider.GetRequiredService<IRepositoryContainer>();
            await container.ImportDataAsync(uploadsPath);
            Console.WriteLine("[DataInitializer] Импорт данных завершён успешно.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[DataInitializer ОШИБКА] Не удалось выполнить импорт: {ex.Message}");
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}