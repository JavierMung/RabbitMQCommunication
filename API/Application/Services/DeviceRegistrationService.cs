using API.Domain.Entities;
using API.Domain.Interfaces;

namespace API.Application.Services
{
    public class DeviceRegistrationService
    {
        private readonly IDeviceRegistrationRepository _repository;

        public DeviceRegistrationService(IDeviceRegistrationRepository repository)
        {
            _repository = repository;
        }

        public async Task RegisterDeviceAsync(string email, string token)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(email));

            if (string.IsNullOrWhiteSpace(token))
                throw new ArgumentException("Token is required", nameof(token));

            await _repository.RegisterDeviceAsync(email, token);
        }

        public async Task<string?> GetTokenByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required", nameof(email));

            return await _repository.GetTokenByEmailAsync(email);
        }
    }
}