using PushNotificationWorker.Application.DTO;
using PushNotificationWorker.Application.Services;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

public class Worker(IServiceProvider services, ILogger<Worker> logger) : BackgroundService
{
	private readonly IServiceProvider _services = services;
	private readonly ILogger<Worker> _logger = logger;
	private FirebaseRabbitCommunicationService? _firebaseRabbitCommunicationService;

	protected override async Task ExecuteAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation("Worker iniciado");
		var factory = _services.GetRequiredService<RabbitConfigurationService>().GetConnectionFactory();
		using var scope = _services.CreateScope();
		_firebaseRabbitCommunicationService = scope.ServiceProvider.GetRequiredService<FirebaseRabbitCommunicationService>();

		await _firebaseRabbitCommunicationService.Initialize(factory, stoppingToken);
		await _firebaseRabbitCommunicationService.ConfigurateQueues();
		await _firebaseRabbitCommunicationService.ConfigureBasicQosAsync();
		await _firebaseRabbitCommunicationService.OnMessageReceivedAsync();
		await _firebaseRabbitCommunicationService.StartCommunication(stoppingToken);

		_logger.LogInformation("Esperando mensajes...");
		await Task.Delay(Timeout.Infinite, stoppingToken);
	}

	public override async Task StopAsync(CancellationToken stoppingToken)
	{
		_logger.LogInformation("Worker detenido, cerrando conexiones...");

		if (_firebaseRabbitCommunicationService != null)
		{
			await _firebaseRabbitCommunicationService.DisposeAsync();
		}
		await base.StopAsync(stoppingToken);
	}
}