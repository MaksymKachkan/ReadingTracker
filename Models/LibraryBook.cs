using System.Text.Json.Serialization;
namespace ReadingTracker.Models;

public enum ReadingStatus { WantToRead, CurrentlyReading, Completed }

public sealed class LibraryBook
{
    public Guid Id { get; set; }
    public Book Book { get; set; } = new();
    public ReadingStatus Status { get; set; } = ReadingStatus.WantToRead;
    public int CurrentPage { get; set; }
    public int? TotalPages { get; set; }
    public int? Rating { get; set; }
    public string Review { get; set; } = "";
    public DateTime AddedOn { get; set; } = DateTime.Now;
    public DateTime? CompletedOn { get; set; }

    [JsonIgnore] public string StatusText => Status switch
    {
        ReadingStatus.CurrentlyReading => "Currently reading",
        ReadingStatus.Completed => "Completed",
        _ => "Want to read"
    };
    [JsonIgnore] public double Progress => Status == ReadingStatus.Completed ? 1 :
        TotalPages is > 0 ? Math.Clamp(CurrentPage / TotalPages.Value, 0, 1) : 0;
    [JsonIgnore] public string ProgressText => TotalPages is > 0 ? $"Page {CurrentPage} / {TotalPages} ({Progress:P0})" : $"Page {CurrentPage} · total unknown";
    [JsonIgnore] public string RatingText => Rating.HasValue ? $"{Rating}/5 stars" : "Not rated";
}
