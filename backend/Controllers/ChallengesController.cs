using System.ComponentModel;
using Habitually.API.Data;
using Habitually.API.DTOs;
using Habitually.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Habitually.API.Enums;

namespace Habitually.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChallengesController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public ChallengesController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Create a new challenge
    [HttpPost]
    public async Task<ActionResult<ChallengeResponse>> CreateChallenge(CreateChallengeRequest request)
    {
        if (request.StartDate == default)
        {
            return BadRequest("A valid start date is required.");
        }

        var challenge = new Challenge
        {
            Name = request.Name,
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description,
            StartDate = request.StartDate,
            DurationDays = request.DurationDays,
            CreatedAt = DateTime.Now,
        };
        _context.Challenges.Add(challenge);
        await _context.SaveChangesAsync();

        var selectedHabitIds = request.HabitsToFollow.Concat(request.HabitsToAvoid).Distinct().ToList();
        var challengeHabits = selectedHabitIds.Select( habitId =>
            new ChallengeHabit
            {
                ChallengeId = challenge.Id,
                HabitId = habitId
            }
        ).ToList();
        _context.ChallengeHabits.AddRange(challengeHabits);
        await _context.SaveChangesAsync();

        var response = new ChallengeResponse
        {
            Id = challenge.Id,
            Name = challenge.Name,
            Description = challenge.Description,
            StartDate = challenge.StartDate,
            DurationDays = challenge.DurationDays,
            EndDate = challenge.StartDate.AddDays(
                challenge.DurationDays - 1),
            CreatedAt = challenge.CreatedAt
        };

        return CreatedAtAction(nameof(GetChallenge), new { id = challenge.Id }, response);
    }

    [HttpGet]
    public async Task<ActionResult<ChallengeResponse>> GetChallenge(int id)
    {
        var challenge = await _context.Challenges
            .FirstOrDefaultAsync(c => c.Id == id);

        if (challenge == null)
        {
            return NotFound();
        }

        var response = new ChallengeResponse
        {
            Id = challenge.Id,
            Name = challenge.Name,
            Description = challenge.Description,
            StartDate = challenge.StartDate,
            DurationDays = challenge.DurationDays,
            EndDate = challenge.StartDate.AddDays(
                challenge.DurationDays - 1),
            CreatedAt = challenge.CreatedAt
        };

        return Ok(response);
    }
}