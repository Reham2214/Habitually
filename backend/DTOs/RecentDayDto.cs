using Habitually.API.Enums;

namespace Habitually.API.DTOs;
public class RecentDayDto
    {
        public DateTime Date { get; set; }

        public int DayNumber { get; set; }

        public DayEvaluation? Evaluation { get; set; }
    }