namespace Habitually.API.Models
{
    public class Challenge
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateOnly StartDate { get; set; }
        public int DurationDays  { get; set; }
        public DateTime CreatedAt {get; set;} 

        public ICollection<ChallengeHabit> ChallangeHabits {get; set;} = new List<ChallengeHabit>();
        public ICollection<ChallengeDayReview> ChallengeDayReviews {get; set;} = new List<ChallengeDayReview>();
    }
}