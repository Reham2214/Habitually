namespace Habitually.API.DTOs;

public class DailyHabitResponse
{
    public int DailyHabitRecordId { get; set; }
    public int ChallengeHabitId { get; set; }
    public int HabitId { get; set; }
    public string HabitName { get; set; } = string.Empty;
    public int HabitType { get; set; }
    public int Status { get; set; }
}