using Habitually.API.Enums;

namespace Habitually.API.Models
{
    public class Habit
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public HabitType Type { get; set; }
        public bool IsPredefined { get; set; }   

        public ICollection<ChallengeHabit> ChallangeHabits {get; set;} = new List<ChallengeHabit>();
    }
}