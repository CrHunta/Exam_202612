using libExam202612.Models;
using System.Globalization;
using System.Text;

namespace libExam202612.Infrastructure;

public class UserRepository : RepositoryBase<User>, IUserRepository
{
    public Task<IEnumerable<User>> GetByRoleAsync(string role)
    {
        var users = _items.Where(u => u.Role.Equals(role, StringComparison.OrdinalIgnoreCase));
        return Task.FromResult(users);
    }

    public async Task ImportFromCsvAsync(string filePath)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Файл не найден: {filePath}", filePath);

        var lines = await File.ReadAllLinesAsync(filePath);
        
        // Пропускаем заголовок
        for (int i = 1; i < lines.Length; i++)
        {
            var line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            // Разбираем CSV-строку (поля заключены в кавычки)
            var values = ParseCsvLine(line);

            if (values.Length >= 5)
            {
                var user = new User
                {
                    LastName = values[0].Trim('"'),
                    FirstName = values[1].Trim('"'),
                    Patronymic = values[2].Trim('"'),
                    Login = values[3].Trim('"'),
                    Role = values[4].Trim('"')
                };

                await AddAsync(user);
            }
        }
    }

    private string[] ParseCsvLine(string line)
    {
        var values = new List<string>();
        var current = new StringBuilder();
        bool inQuotes = false;

        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
                continue;
            }

            if (c == ',' && !inQuotes)
            {
                values.Add(current.ToString());
                current.Clear();
            }
            else
            {
                current.Append(c);
            }
        }

        if (current.Length > 0 || line.EndsWith(","))
        {
            values.Add(current.ToString());
        }

        return values.ToArray();
    }
}