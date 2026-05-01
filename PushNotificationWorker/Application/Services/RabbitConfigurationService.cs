using RabbitMQ.Client;
using System.Threading.Channels;

namespace PushNotificationWorker.Application.Services
{
	public class RabbitConfigurationService
	{
		private readonly ILogger<RabbitConfigurationService> _logger;
		private readonly IConfiguration _configuration;
		private static ConnectionFactory? _factory;

		public RabbitConfigurationService(ILogger<RabbitConfigurationService> logger, IConfiguration configuration)
		{
			_logger = logger;
			_configuration = configuration;
		}

		public ConnectionFactory GetConnectionFactory()
		{
			if (_factory == null)
			{
				var hostName = _configuration["RabbitMQ:HostName"] ?? "localhost";
				var userName = _configuration["RabbitMQ:UserName"] ?? "guest";
				var password = _configuration["RabbitMQ:Password"] ?? "guest";

				_factory = new ConnectionFactory
				{
					HostName = hostName,
					Port = 5672,
					UserName = userName,
					Password = password,
					AutomaticRecoveryEnabled = true,
					NetworkRecoveryInterval = TimeSpan.FromSeconds(10)
				};

				_logger.LogInformation("RabbitMQ configurado - Host: {Host}, Usuario: {User}", hostName, userName);
			}

			return _factory;
		}
	}
}
