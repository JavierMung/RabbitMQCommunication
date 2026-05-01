using FirebaseAdmin.Messaging;
using Newtonsoft.Json;
using PushNotificationWorker.Application.DTO;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Text;
using System.Threading.Channels;

namespace PushNotificationWorker.Application.Services
{
	internal class FirebaseRabbitCommunicationService
	{
		private readonly IServiceProvider _services;
		private readonly ILogger<FirebaseRabbitCommunicationService> _logger;
		private readonly IConfiguration _configuration;
		private IChannel? _channel;
		private IConnection? _connection;
		private AsyncEventingBasicConsumer? _consumer;
		private readonly string _mainQueue;
		private readonly string _retryQueue;
		private readonly string _deadLetterQueue;
		private readonly int _maxRetries;
		public FirebaseRabbitCommunicationService(ILogger<FirebaseRabbitCommunicationService> logger, IServiceProvider services, IConfiguration configuration)
		{
			_services = services;
			_logger = logger;
			_configuration = configuration;

			// Obtener configuración una sola vez
			_mainQueue = _configuration.GetValue<string>("RabbitMQ:MainQueue") ?? "push_notifications";
			_retryQueue = _configuration.GetValue<string>("RabbitMQ:RetryQueue") ?? "push_notifications_retry";
			_deadLetterQueue = _configuration.GetValue<string>("RabbitMQ:DeadLetterQueue") ?? "push_notifications_dlq";
			_maxRetries = _configuration.GetValue<int>("RabbitMQ:MaxRetries", 3);
		}
		#region Public Methods
		public async Task Initialize(ConnectionFactory factory, CancellationToken stoppingToken)
		{
			foreach (var attempt in Enumerable.Range(1, 5))
			{
				try
				{
					_connection = await factory.CreateConnectionAsync(stoppingToken);
					_channel = await _connection.CreateChannelAsync(null, stoppingToken);
					_consumer = new AsyncEventingBasicConsumer(_channel);
					_logger.LogInformation("Conexión a RabbitMQ establecida en el intento {Attempt}", attempt);
					return;
				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error al conectar a RabbitMQ en el intento {Attempt}. Reintentando...", attempt);
					await Task.Delay((int)Math.Pow(2, attempt) * 1000, stoppingToken);
				}
			}
			try
			{
				_connection = await factory.CreateConnectionAsync(stoppingToken);
				_channel = await _connection.CreateChannelAsync(null, stoppingToken);
				_consumer = new AsyncEventingBasicConsumer(_channel);
			}
			catch (Exception ex)
			{
				_logger.LogError(ex, "Error al conectar a RabbitMQ ");
			}
		}
		public async Task ConfigurateQueues()
		{
			if (_channel == null)
			{
				throw new InvalidOperationException("Canal no configurado. Asegúrate de llamar a Iinitialize primero.");
			}

			await _channel.QueueDeclareAsync(
					queue: _deadLetterQueue,
					durable: true,
					exclusive: false,
					autoDelete: false,
					arguments: null);

			var retryArgs = new Dictionary<string, object?>
				{
					{ "x-dead-letter-exchange", "" },
					{ "x-dead-letter-routing-key", _mainQueue }
				};

			await _channel.QueueDeclareAsync(
				queue: _retryQueue,
				durable: true,
				exclusive: false,
				autoDelete: false,
				arguments: retryArgs);

			var mainArgs = new Dictionary<string, object?>
		{
			{ "x-dead-letter-exchange", "" },
			{ "x-dead-letter-routing-key", _deadLetterQueue }
		};

			await _channel.QueueDeclareAsync(
				queue: _mainQueue,
				durable: true,
				exclusive: false,
				autoDelete: false,
				arguments: mainArgs);
		}
		public async Task ConfigureBasicQosAsync()
		{
			if (_channel == null)
			{
				throw new InvalidOperationException("Canal no configurado. Asegúrate de llamar a Iinitialize primero.");
			}
			await _channel.BasicQosAsync(0, 1, false);
		}
		public async Task OnMessageReceivedAsync()
		{
			if (_channel == null)
			{
				throw new InvalidOperationException("Canal no configurado. Asegúrate de llamar a Iinitialize primero.");
			}

			if (_consumer == null)
			{
				throw new InvalidOperationException("Consumidor no configurado. Asegúrate de llamar a Iinitialize primero.");
			}

			_consumer.ReceivedAsync += async (sender, ea) =>
			{
				try
				{
					var dto = DeserializeMessage(ea.Body.ToArray());

					if (dto is null)
					{
						await _channel.BasicNackAsync(ea.DeliveryTag, false, false);
						return;
					}

					using var scope = _services.CreateScope();
					var useCase = scope.ServiceProvider.GetRequiredService<SendPushNotificationUseCase>();

					await useCase.ExecuteAsync(dto);
					await _channel.BasicAckAsync(ea.DeliveryTag, false);

				}
				catch (Exception ex)
				{
					_logger.LogError(ex, "Error al procesar el mensaje. Enviando a retry.");
					await HandleRetryAsync(ea);
				}
			};
		}
		public async Task StartCommunication(CancellationToken stoppingToken)
		{
			if (_channel == null)
			{
				throw new InvalidOperationException("Canal no configurado. Asegúrate de llamar a StartConnection primero.");
			}

			if (_consumer == null)
			{
				throw new InvalidOperationException("Consumidor no configurado. Asegúrate de llamar a StartConnection primero.");
			}

			await _channel.BasicConsumeAsync(
			queue: _mainQueue,
			autoAck: false,
			consumer: _consumer,
			cancellationToken: stoppingToken);
		}
		public async Task DisposeAsync()
		{
			if (_channel != null)
			{
				await _channel.CloseAsync();
				_channel.Dispose();
			}
			if (_connection != null)
			{
				await _connection.CloseAsync();
				_connection.Dispose();
			}
		}
		#endregion

		#region Private Methods
		private static MessageDTO? DeserializeMessage(byte[] body)
		{
			var json = Encoding.UTF8.GetString(body);
			using (var stringReader = new System.IO.StringReader(json))
			using (var jsonReader = new JsonTextReader(stringReader))
			{
				return JsonSerializer.CreateDefault().Deserialize<MessageDTO>(jsonReader);
			}
		}
		private async Task HandleRetryAsync(BasicDeliverEventArgs ea)
		{
			if (_channel is null)
			{
				return;
			}

			var retryCount = GetRetryCount(ea.BasicProperties);

			if (retryCount >= _maxRetries)
			{
				await _channel.BasicNackAsync(ea.DeliveryTag, false, false);
				return;
			}

			var newRetry = retryCount + 1;

			var props = new BasicProperties
			{
				Persistent = true,
				Headers = new Dictionary<string, object?>
			{
				{ "x-retry", Encoding.UTF8.GetBytes(newRetry.ToString()) }
			},
				Expiration = ((int)Math.Pow(2, newRetry) * 1000).ToString()
			};

			await _channel.BasicPublishAsync(
				exchange: "",
				routingKey: _retryQueue,
				mandatory: false,
				basicProperties: props,
				body: ea.Body);

			await _channel.BasicAckAsync(ea.DeliveryTag, false);
		}
		private static int GetRetryCount(IReadOnlyBasicProperties? props)
		{
			if (props?.Headers is null)
			{
				return 0;
			}

			if (!props.Headers.TryGetValue("x-retry", out var value) || value is not byte[] bytes)
			{
				return 0;
			}

			try
			{
				return Convert.ToInt32(Encoding.UTF8.GetString(bytes));
			}
			catch
			{
				return 0;
			}
		}
		#endregion
	}
}
