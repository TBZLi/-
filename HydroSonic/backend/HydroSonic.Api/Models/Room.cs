namespace HydroSonic.Api.Models;

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Status { get; set; } = "Idle";
    public int? CurrentOrderId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}