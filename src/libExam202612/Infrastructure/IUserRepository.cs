using libExam202612.Models;

namespace libExam202612.Infrastructure;

public interface IUserRepository : IRepository<User>
{
    Task<IEnumerable<User>> GetByRoleAsync(string role);
    Task ImportFromCsvAsync(string filePath);
}
