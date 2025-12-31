using EventEase.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace EventEase.Services
{
    public class RegistrationService
    {
        private readonly string _filePath;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);

        public RegistrationService(string contentRoot)
        {
            var dataDir = Path.Combine(contentRoot, "Data");
            if (!Directory.Exists(dataDir)) Directory.CreateDirectory(dataDir);
            _filePath = Path.Combine(dataDir, "registrations.json");
            if (!File.Exists(_filePath)) File.WriteAllText(_filePath, "[]");
        }

        public async Task<List<RegistrationRecord>> GetAllAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                return JsonSerializer.Deserialize<List<RegistrationRecord>>(json) ?? new List<RegistrationRecord>();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task AddAsync(RegistrationRecord record)
        {
            await _semaphore.WaitAsync();
            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                var list = JsonSerializer.Deserialize<List<RegistrationRecord>>(json) ?? new List<RegistrationRecord>();
                list.Add(record);
                await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true }));
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task<List<RegistrationRecord>> GetByUserEmailAsync(string email)
        {
            var all = await GetAllAsync();
            var result = all.Where(r => r.Email.Equals(email, System.StringComparison.OrdinalIgnoreCase)).ToList();
            return result;
        }
    }
}
