using FirebaseAdmin.Messaging;

internal interface IFirebaseMessagingService
{
	public void CreateFirebaseApp();
	public Task<string> SendAsync(Message message);
}