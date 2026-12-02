using System.IO;

namespace libExam202612.Infrastructure;

public interface IRepositoryContainer : IDisposable
{
    IUserRepository Users { get; }

    /// <summary>
    /// Импортирует данные из CSV-файлов в соответствующие коллекции
    /// </summary>
    /// <param name="importFolderPath">Путь к папке с импортными файлами</param>
    Task ImportDataAsync(string importFolderPath);
}