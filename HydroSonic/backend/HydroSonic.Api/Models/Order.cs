namespace HydroSonic.Api.Models;

public class Order
{
    public int Id { get; set; }
    public string OrderNo { get; set; }
    public int RoomId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "InProgress";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}