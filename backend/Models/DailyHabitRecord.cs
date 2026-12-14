using Habitually.API.Enums;

namespace Habitually.API.Models
{
    public class DailyHabitRecord
    {
        public int Id {get; set;}
        public int ChallengeHabitId { get; set; }
        public DateOnly Date { get; set; }
        public HabitStatus Status  {get; set;}
        public ChallengeHabit ChallengeHabit { get; set; } = null!;
    }
}