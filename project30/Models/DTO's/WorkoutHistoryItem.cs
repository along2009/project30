namespace project30.Models.DTOs;

public class WorkoutHistoryItem
{
    public int LogId { get; set; }
    public string WorkoutTitle { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public DateTime CompletedDate { get; set; }
    public bool IsDone { get; set; }
}