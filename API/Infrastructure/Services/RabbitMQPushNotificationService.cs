using API.Domain.Interfaces;
using FirebaseAdmin.Messaging;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace API.Infrastructure.Services
{
    public class RabbitMQPushNotificationService : IPushNotificationService
    {
        private readonly IDeviceRegistrationRepository _deviceRepository;

        public RabbitMQPushNotificationService(IDeviceRegistrationRepository deviceRepository)
        {
            _deviceRepository = deviceRepository;
        }

        public async Task SendNotificationAsync(string token, string title, string body)
        {
            var host = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";
            var factory = new ConnectionFactory()
            {
                HostName = host,
                Port = 5672,
            };

            var connection = await factory.CreateConnectionAsync();
            var channel = await connection.CreateChannelAsync();

            var message = new Message()
            {
                Token = token,
                Notification = new Notification()
                {
                    Title = title,
                    Body = body
                }
            };

            var notificationString = JsonConvert.SerializeObject(message);
            var messageBody = Encoding.UTF8.GetBytes(notificationString);

            await channel.BasicPublishAsync(
                exchange: "",
                routingKey: "push_notifications",
                body: messageBody);

            await connection.CloseAsync();
        }

        public async Task SendNotificationByEmailAsync(string email, string title, string body)
        {
            var token = await _deviceRepository.GetTokenByEmailAsync(email);

            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException($"No token found for email: {email}");

            await SendNotificationAsync(token, title, body);
        }
    }
}