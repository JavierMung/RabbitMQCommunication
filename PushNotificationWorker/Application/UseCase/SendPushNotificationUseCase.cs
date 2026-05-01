using FirebaseAdmin.Messaging;
using PushNotificationWorker.Application.DTO;

internal class SendPushNotificationUseCase : ISendPushNotificationUseCase
{
	private readonly IFirebaseMessagingService _firebaseMessagingService;
	public SendPushNotificationUseCase(IFirebaseMessagingService firebaseMessagingService)
	{
		_firebaseMessagingService = firebaseMessagingService;
	}
	public async Task ExecuteAsync(MessageDTO message)
	{
		var messageToSend = new Message()
		{
			Token = message.token,
			Notification = new FirebaseAdmin.Messaging.Notification()
			{
				Title = message.notification.title,
				Body = message.notification.body
			}
		};
		_firebaseMessagingService.CreateFirebaseApp();
		await _firebaseMessagingService.SendAsync(messageToSend);
	}
}