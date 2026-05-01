using API.Domain.Entities;

namespace API.Domain.Interfaces
{
    public interface IPushNotificationService
    {
        Task SendNotificationAsync(string token, string title, string body);
        Task SendNotificationByEmailAsync(string email, string title, string body);
    }
}