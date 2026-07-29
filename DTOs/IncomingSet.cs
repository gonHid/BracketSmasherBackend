namespace BracketSmasherBackend.DTOs;

public class IncomingSet
{
    public long SetId { get; set; }

    public string EventName { get; set; } = "";

    public string OpponentName { get; set; } = "";

    public string State { get; set; } = "";

    public DateTime StartTime { get; set; }
}