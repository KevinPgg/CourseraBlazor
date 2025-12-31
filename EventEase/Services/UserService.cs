using EventEase.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace EventEase.Services
{
    public class UserService
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public UserService(string contentRoot)
        {
            var dataDir = Path.Combine(contentRoot, "Data");
            if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
            _filePath = Path.Combine(dataDir, "users.json");
            if (!File.Exists(_filePath)) File.WriteAllText(_filePath, "[]");
        }

        public async Task<List<User>> GetAllAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var users = await GetAllAsync();
            return users.FirstOrDefault(u => u.Email.Equals(email, System.StringComparison.OrdinalIgnoreCase));
        }

        public async Task AddAsync(User user)
        {
            await _semaphore.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var users = JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
                users.Add(user);
                await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true }));
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }
}
