namespace API.Application.DTOs
{
    public class SendNotificationRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
    }
}