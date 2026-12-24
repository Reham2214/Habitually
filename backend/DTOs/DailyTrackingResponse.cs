namespace Habitually.API.DTOs;
public class DailyTrackingResponse
{
    public int ChallengeId { get; set; }
    public string ChallengeName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public int DayNumber { get; set; }
    public int DurationDays { get; set; }
    public bool IsWithinChallenge { get; set; }

    public List<DailyHabitResponse> Habits { get; set; } = [];

    public int? Evaluation { get; set; }
}