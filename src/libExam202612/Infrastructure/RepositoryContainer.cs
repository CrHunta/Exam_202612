using System.IO;

namespace libExam202612.Infrastructure;

public class RepositoryContainer : IRepositoryContainer, IDisposable
{
    public IUserRepository Users { get; }
    
    private bool _disposed = false;

    public RepositoryContainer()
    {
        Users = new UserRepository();
    }

    /// <summary>
    /// Импортирует данные из CSV-файлов в соответствующие коллекции
    /// </summary>
    /// <param name="importFolderPath">Путь к папке с импортными файлами</param>
    public async Task ImportDataAsync(string importFolderPath)
    {
        if (!Directory.Exists(importFolderPath))
            throw new DirectoryNotFoundException($"Папка не найдена: {importFolderPath}");

        // Определяем пути к файлам
        var usersFilePath = Path.Combine(importFolderPath, "Users_import.csv");

        // Импорт данных
        if (File.Exists(usersFilePath))
            await Users.ImportFromCsvAsync(usersFilePath);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                (Users as IDisposable)?.Dispose();
            }
            _disposed = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}