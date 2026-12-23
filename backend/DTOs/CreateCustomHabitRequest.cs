using Habitually.API.Enums;

namespace Habitually.API.DTOs;
public class CreateCustomHabitRequest
{
    public string Name { get; set; } = string.Empty;
    public HabitType Type { get; set; }
}