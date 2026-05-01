using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using System;
using System.Collections.Generic;
using System.Text;

namespace PushNotificationWorker.Infrastructure.ExternalServices
{
	internal class FirebaseMessagingService : IFirebaseMessagingService
	{
		private readonly string _firebaseConfigPath;

		public FirebaseMessagingService(IConfiguration configuration)
		{
			_firebaseConfigPath = configuration["Firebase:FileConfig"] ?? string.Empty;
		}

		public void CreateFirebaseApp()
		{
			if (FirebaseApp.DefaultInstance == null)
			{
				using var stream = new FileStream(_firebaseConfigPath, FileMode.Open, FileAccess.Read);

				var credential = CredentialFactory
					.FromStream<ServiceAccountCredential>(stream)
					.ToGoogleCredential();

				FirebaseApp.Create(new AppOptions()
				{
					Credential = credential
				});
			}
		}
		public Task<string> SendAsync(Message message)
		{
			return FirebaseMessaging.DefaultInstance.SendAsync(message);
		}
	}
}
