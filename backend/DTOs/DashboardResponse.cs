using Habitually.API.Enums;

namespace Habitually.API.DTOs;
public class DashboardResponse
    {
        public bool HasActiveChallenge { get; set; }

        public string ChallengeName { get; set; } = "";

        public int CurrentDay { get; set; }

        public int DurationDays { get; set; }

        public int DaysRemaining { get; set; }

        public double ProgressPercentage { get; set; }

        public int TotalHabits { get; set; }

        public int TotalDone { get; set; }

        public int BuildCompleted { get; set; }

        public int BuildTotal { get; set; }

        public int AvoidCompleted { get; set; }

        public int AvoidTotal { get; set; }

        public int GreenDays { get; set; }

        public int YellowDays { get; set; }

        public int RedDays { get; set; }

        public int GreenStreak { get; set; }

        public List<RecentDayDto> RecentDays { get; set; } = new();
    }