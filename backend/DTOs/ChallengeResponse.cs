using System.ComponentModel.DataAnnotations;

namespace Habitually.API.DTOs;
public class ChallengeResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }

    public int DurationDays { get; set; }

    public DateOnly EndDate { get; set; }

    public DateTime CreatedAt { get; set; }
}