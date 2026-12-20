using System.ComponentModel;
using Habitually.API.Data;
using Habitually.API.DTOs;
using Habitually.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Habitually.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HabitsController : ControllerBase
{
   private readonly ApplicationDbContext _context;
   public HabitsController(ApplicationDbContext context)
    {
        _context= context;
    }

    [HttpGet("predefined")]
    public async Task<ActionResult<List<HabitResponse>>> GetPredefinedHabits()
    {
        var habits = await _context.Habits.Where(h => h.IsPredefined).Select(
            h => new HabitResponse
            {
                Id = h.Id,
                Name= h.Name,
                Type= h.Type
            }
        ).ToListAsync();

        return Ok(habits);
    }
}