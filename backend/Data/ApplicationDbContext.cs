using Habitually.API.Models;
using Microsoft.EntityFrameworkCore;

namespace Habitually.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options): base(options)
        {
        }
        public DbSet<Habit> Habits => Set<Habit>();
        public DbSet<Challenge> Challenges => Set<Challenge>();
        public DbSet<ChallengeHabit> ChallengeHabits => Set<ChallengeHabit>();
        public DbSet<DailyHabitRecord> DailyHabitRecords => Set<DailyHabitRecord>();
        public DbSet<ChallengeDayReview> ChallengeDayReviews => Set<ChallengeDayReview>();
        
    }
}