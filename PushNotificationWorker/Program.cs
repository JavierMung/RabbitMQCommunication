using PushNotificationWorker.Application.Services;
using PushNotificationWorker.Infrastructure.ExternalServices;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();
builder.Services.AddScoped<IFirebaseMessagingService, FirebaseMessagingService>();
builder.Services.AddScoped<FirebaseRabbitCommunicationService>();
builder.Services.AddScoped<SendPushNotificationUseCase>();
builder.Services.AddSingleton<RabbitConfigurationService>();

builder.Services.AddLogging(logging =>
{
	logging.ClearProviders();
	logging.AddConsole();
	logging.AddDebug();
	logging.SetMinimumLevel(LogLevel.Information);
});
var host = builder.Build();
host.Run();
