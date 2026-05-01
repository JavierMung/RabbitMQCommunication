using API.Domain.Entities;
using API.Domain.Interfaces;
using System.Collections.Concurrent;

namespace API.Infrastructure.Repositories
{
    public class InMemoryDeviceRegistrationRepository : IDeviceRegistrationRepository
    {
        private readonly ConcurrentDictionary<string, DeviceRegistration> _registrations = new();

        public Task RegisterDeviceAsync(string email, string token)
        {
            var registration = new DeviceRegistration
            {
                Email = email,
                Token = token,
                RegisteredAt = DateTime.UtcNow
            };

            _registrations.AddOrUpdate(email, registration, (key, existing) => registration);
            return Task.CompletedTask;
        }

        public Task<string?> GetTokenByEmailAsync(string email)
        {
            _registrations.TryGetValue(email, out var registration);
            return Task.FromResult(registration?.Token);
        }

        public Task<IEnumerable<DeviceRegistration>> GetAllRegistrationsAsync()
        {
            return Task.FromResult(_registrations.Values.AsEnumerable());
        }
    }
}