using Habitually.API.Enums;

namespace Habitually.API.Models
{
    public class ChallengeDayReview
    {
        public int Id {get; set;}
        public int ChallengeId  { get; set; }
        public DateOnly ReviewDate  { get; set; }
        public DayEvaluation Evaluation   {get; set;}
        public Challenge Challenge { get; set; } = null!;
    }
}