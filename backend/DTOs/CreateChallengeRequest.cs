using System.ComponentModel.DataAnnotations;

namespace Habitually.API.DTOs;
public class CreateChallengeRequest
{
    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public DateOnly StartDate { get; set; }

    [Range(1, 365)]
    public int DurationDays { get; set; }

    public List<int> HabitsToFollow { get; set; } = [];
    public List<int> HabitsToAvoid  { get; set; } = [];

}