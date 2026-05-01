namespace API.Domain.Entities
{
    public class DeviceRegistration
    {
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime RegisteredAt { get; set; }
    }
}