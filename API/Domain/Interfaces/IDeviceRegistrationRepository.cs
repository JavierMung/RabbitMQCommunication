using API.Domain.Entities;

namespace API.Domain.Interfaces
{
    public interface IDeviceRegistrationRepository
    {
        Task RegisterDeviceAsync(string email, string token);
        Task<string?> GetTokenByEmailAsync(string email);
        Task<IEnumerable<DeviceRegistration>> GetAllRegistrationsAsync();
    }
}