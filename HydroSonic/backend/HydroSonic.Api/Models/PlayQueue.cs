namespace HydroSonic.Api.Models;

public class PlayQueue
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public int SongId { get; set; }
    public int RequestedByUserId { get; set; }
    public DateTime RequestedAt { get; set; } = DateTime.Now;
    public string Status { get; set; } = "Pending";
    public int Priority { get; set; } = 0;
}