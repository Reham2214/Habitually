
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Habitually.API.Data;
using Habitually.API.Models;
using Habitually.API.Enums;
using Habitually.API.DTOs;

namespace Habitually.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DailyTrackingController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DailyTrackingController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: api/dailytracking/today
    [HttpGet("today")]
    public async Task<IActionResult> GetTodayTracking()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        // Get the most recently created challenge
        var challenge = await _context.Challenges
            .Include(c => c.ChallangeHabits)
                .ThenInclude(ch => ch.Habit)
            .OrderByDescending(c => c.CreatedAt)
            .ThenByDescending(c => c.Id)
            .FirstOrDefaultAsync();

        if (challenge == null)
        {
            return NotFound("No challenge found.");
        }

        // Calculate the challenge day
        int dayNumber = today.DayNumber -
                        challenge.StartDate.DayNumber + 1;

        if (dayNumber < 1 || dayNumber > challenge.DurationDays)
        {
            return Ok(new
            {
                challengeId = challenge.Id,
                challengeName = challenge.Name,
                date = today,
                dayNumber,
                durationDays = challenge.DurationDays,
                isWithinChallenge = false,
                habits = new List<object>(),
                evaluation = (int?)null
            });
        }

        // Get existing records for today
        var records = await _context.DailyHabitRecords
            .Where(r =>
                r.Date == today &&
                r.ChallengeHabit.ChallengeId == challenge.Id)
            .ToListAsync();

        // Create missing records
        foreach (var challengeHabit in challenge.ChallangeHabits)
        {
            bool recordExists = records.Any(r =>
                r.ChallengeHabitId == challengeHabit.Id);

            if (!recordExists)
            {
                var record = new DailyHabitRecord
                {
                    ChallengeHabitId = challengeHabit.Id,
                    Date = today,
                    Status = HabitStatus.Pending
                };

                _context.DailyHabitRecords.Add(record);
                records.Add(record);
            }
        }

        // Get today's overall evaluation
        var review = await _context.ChallengeDayReviews
            .FirstOrDefaultAsync(r =>
                r.ChallengeId == challenge.Id &&
                r.ReviewDate == today);

        await _context.SaveChangesAsync();

        // Prepare the response
        var response = new
        {
            challengeId = challenge.Id,
            challengeName = challenge.Name,
            date = today,
            dayNumber,
            durationDays = challenge.DurationDays,
            isWithinChallenge = true,

            habits = challenge.ChallangeHabits.Select(ch =>
            {
                var record = records.First(r =>
                    r.ChallengeHabitId == ch.Id);

                return new
                {
                    dailyHabitRecordId = record.Id,
                    challengeHabitId = ch.Id,
                    habitId = ch.HabitId,
                    habitName = ch.Habit.Name,
                    habitType = (int)ch.Habit.Type,
                    status = (int)record.Status
                };
            }).ToList(),

            evaluation = review == null
                ? (int?)null
                : (int)review.Evaluation
        };

        return Ok(response);
    }

    // PUT: api/dailytracking/habit/5
    [HttpPut("habit/{id}")]
    public async Task<IActionResult> UpdateHabitStatus(int id, UpdateDailyHabitRequest request)
    {
        var record = await _context.DailyHabitRecords
            .FirstOrDefaultAsync(r => r.Id == id);

        if (record == null)
        {
            return NotFound("Daily habit record not found.");
        }

        record.Status = (HabitStatus)request.Status;

        await _context.SaveChangesAsync();

        return Ok();
    }

    // PUT: api/dailytracking/evaluation/5
    [HttpPut("evaluation/{challengeId}")]
    public async Task<IActionResult> UpdateEvaluation( int challengeId, UpdateDayEvaluationRequest request)
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        var review = await _context.ChallengeDayReviews
            .FirstOrDefaultAsync(r =>
                r.ChallengeId == challengeId &&
                r.ReviewDate == today);

        if (review == null)
        {
            review = new ChallengeDayReview
            {
                ChallengeId = challengeId,
                ReviewDate = today,
                Evaluation = (DayEvaluation)request.Evaluation
            };

            _context.ChallengeDayReviews.Add(review);
        }
        else
        {
            review.Evaluation =
                (DayEvaluation)request.Evaluation;
        }

        await _context.SaveChangesAsync();

        return Ok();
    }
}