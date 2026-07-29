namespace BracketSmasherBackend.Models
{
    public class Device
    {
        public int Id { get; set; }

        public long PlayerId { get; set; }

        public string PushToken { get; set; } = "";

        public string? LastNotifiedSetId { get; set; }
    }
}
