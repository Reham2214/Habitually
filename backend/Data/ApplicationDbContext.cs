using Habitually.API.Models;
using Habitually.API.Enums;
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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Habit>().HasData(
                new Habit
                {
                    Id = 1,
                    Name = "Read a book",
                    Type = HabitType.Build,
                    IsPredefined = true
                },
                new Habit
                {
                    Id = 2,
                    Name = "Exercise",
                    Type = HabitType.Build,
                    IsPredefined = true
                },
                new Habit
                {
                    Id = 3,
                    Name = "Drink 2L of water",
                    Type = HabitType.Build,
                    IsPredefined = true
                },
                new Habit
                {
                    Id = 4,
                    Name = "Wake up at 6 AM",
                    Type = HabitType.Build,
                    IsPredefined = true
                },

                // Avoid habits
                new Habit
                {
                    Id = 5,
                    Name = "Excessive social media",
                    Type = HabitType.Avoid,
                    IsPredefined = true
                },
                new Habit
                {
                    Id = 6,
                    Name = "Eating junk food",
                    Type = HabitType.Avoid,
                    IsPredefined = true
                },
                new Habit
                {
                    Id = 7,
                    Name = "Staying up late",
                    Type = HabitType.Avoid,
                    IsPredefined = true
                }
            );
        }
    }
}