using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Habitually.API.Data;
using Habitually.API.Models;
using Habitually.API.Enums;
using Habitually.API.DTOs;

namespace Habitually.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetDashboard()
        {
            var today = DateOnly.FromDateTime(DateTime.Today);

            // Get the latest challenge
            var challenge = await _context.Challenges
                .OrderByDescending(c => c.CreatedAt)
                .ThenByDescending(c => c.Id)
                .FirstOrDefaultAsync();

            if (challenge == null)
            {
                return Ok(new DashboardResponse());
            }

            var startDate = challenge.StartDate;
            var endDate = startDate.AddDays(challenge.DurationDays - 1);

            // Check whether the challenge is currently active
            if (today < startDate || today > endDate)
            {
                return Ok(new DashboardResponse());
            }

            // Calculate challenge progress
            int currentDay = today.DayNumber - startDate.DayNumber + 1;
            int daysRemaining = challenge.DurationDays - currentDay;

            double progressPercentage =
                Math.Round((double)currentDay / challenge.DurationDays * 100, 0);

            // Get all habits belonging to this challenge
            var challengeHabits = await _context.ChallengeHabits
                .Include(ch => ch.Habit)
                .Where(ch => ch.ChallengeId == challenge.Id)
                .ToListAsync();

            int buildTotal = challengeHabits
                .Count(ch => ch.Habit.Type == HabitType.Build);

            int avoidTotal = challengeHabits
                .Count(ch => ch.Habit.Type == HabitType.Avoid);

            // Get today's daily habit records
            var todayRecords = await _context.DailyHabitRecords
                .Include(r => r.ChallengeHabit)
                    .ThenInclude(ch => ch.Habit)
                .Where(r =>
                    r.ChallengeHabit.ChallengeId == challenge.Id &&
                    r.Date == today)
                .ToListAsync();

            // Build habits count as done when Completed
            int buildCompleted = todayRecords.Count(r =>
                r.ChallengeHabit.Habit.Type == HabitType.Build &&
                r.Status == HabitStatus.Completed);

            // Avoid habits count as done when NotCompleted
            int avoidCompleted = todayRecords.Count(r =>
                r.ChallengeHabit.Habit.Type == HabitType.Avoid &&
                r.Status == HabitStatus.Completed);

            int totalDone = buildCompleted + avoidCompleted;
            int totalHabits = buildTotal + avoidTotal;

            // Get all day evaluations
            var reviews = await _context.ChallengeDayReviews
                .Where(r =>
                    r.ChallengeId == challenge.Id &&
                    r.ReviewDate <= today)
                .ToListAsync();

            var reviewDictionary = reviews.ToDictionary(
                r => r.ReviewDate,
                r => r.Evaluation
            );

            // Calculate statistics
            int greenDays = reviews.Count(r =>
                r.Evaluation == DayEvaluation.Good);

            int yellowDays = reviews.Count(r =>
                r.Evaluation == DayEvaluation.Average);

            int redDays = reviews.Count(r =>
                r.Evaluation == DayEvaluation.Difficult);

            // Calculate consecutive green days
            int greenStreak = 0;

            var streakDate = today;

            // If today has not been evaluated, start from yesterday
            if (!reviewDictionary.ContainsKey(streakDate))
            {
                streakDate = streakDate.AddDays(-1);
            }

            while (streakDate >= startDate)
            {
                if (reviewDictionary.TryGetValue(
                    streakDate, out var evaluation) &&
                    evaluation == DayEvaluation.Good)
                {
                    greenStreak++;
                    streakDate = streakDate.AddDays(-1);
                }
                else
                {
                    break;
                }
            }

            // Get the last seven challenge days
            var recentDays = new List<RecentDayDto>();

            var firstDay = today.AddDays(-6);

            if (firstDay < startDate)
            {
                firstDay = startDate;
            }

            for (var date = firstDay; date <= today; date = date.AddDays(1))
            {
                DayEvaluation? evaluation = null;

                if (reviewDictionary.TryGetValue(date, out var result))
                {
                    evaluation = result;
                }

                recentDays.Add(new RecentDayDto
                {
                    Date = date.ToDateTime(TimeOnly.MinValue),
                    DayNumber = date.DayNumber - startDate.DayNumber + 1,
                    Evaluation = evaluation
                });
            }

            var response = new DashboardResponse
            {
                HasActiveChallenge = true,

                ChallengeName = challenge.Name,
                CurrentDay = currentDay,
                DurationDays = challenge.DurationDays,
                DaysRemaining = daysRemaining,
                ProgressPercentage = progressPercentage,

                TotalHabits = totalHabits,
                TotalDone = totalDone,

                BuildCompleted = buildCompleted,
                BuildTotal = buildTotal,

                AvoidCompleted = avoidCompleted,
                AvoidTotal = avoidTotal,

                GreenDays = greenDays,
                YellowDays = yellowDays,
                RedDays = redDays,
                GreenStreak = greenStreak,

                RecentDays = recentDays
            };

            return Ok(response);
        }
    }
}