using System;
using System.Collections.Generic;
using System.Text;

namespace PushNotificationWorker.Application.DTO
{
	internal class MessageDTO
	{
		public string token {  get; set; }
		public Notification notification { get; set; }
	}

	internal class Notification
	{
		public string title { get; set; }
		public string body { get; set; }
	}
}
