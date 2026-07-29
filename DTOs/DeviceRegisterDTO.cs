namespace BracketSmasherBackend.DTOs
{
    public class DeviceRegisterDTO
    {
        public long PlayerId { get; set; }

        public string PushToken { get; set; } = string.Empty;
    }
}
