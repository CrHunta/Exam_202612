using System.IO;

namespace libExam202612.Infrastructure;

public class RepositoryContainer : IRepositoryContainer, IDisposable
{
    // Напишите свою реализацию для этого класса.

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
