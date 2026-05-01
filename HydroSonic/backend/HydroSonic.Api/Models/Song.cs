namespace HydroSonic.Api.Models;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Artist { get; set; }
    public string Genre { get; set; }
    public string CoverPath { get; set; } = "";
    public string FilePath { get; set; } = "";
    public int Duration { get; set; }
    public int PlayCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}