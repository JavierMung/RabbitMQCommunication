namespace API.Domain.Entities
{
    public class PushNotificationMessage
    {
        public string Email { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}