using Habitually.API.Enums;

namespace Habitually.API.DTOs;
public class HabitResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public HabitType Type { get; set; }

}