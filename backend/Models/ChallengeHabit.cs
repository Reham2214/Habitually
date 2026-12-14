namespace Habitually.API.Models
{
    public class ChallengeHabit
    {
        public int Id {get; set;}
        public int ChallangeId {get; set;}
        public int HabitId {get; set;}

        public Challenge Challenge { get; set; } = null!;
        public Habit Habit { get; set; } = null!;
        public ICollection<DailyHabitRecord> DailyHabitRecords { get; set; } = new List<DailyHabitRecord>();

    }
}