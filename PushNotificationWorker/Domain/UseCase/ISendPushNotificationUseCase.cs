using PushNotificationWorker.Application.DTO;

internal interface ISendPushNotificationUseCase
{
	public Task ExecuteAsync(MessageDTO message);
}