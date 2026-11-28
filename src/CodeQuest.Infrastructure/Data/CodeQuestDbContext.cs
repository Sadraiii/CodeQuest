using CodeQuest.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Data;

public class CodeQuestDbContext(DbContextOptions<CodeQuestDbContext> options) : DbContext(options)
{
    public DbSet<Learner> Learners => Set<Learner>();
    public DbSet<Track> Tracks => Set<Track>();
    public DbSet<Lesson> Lessons => Set<Lesson>();
    public DbSet<LessonCompletion> LessonCompletions => Set<LessonCompletion>();
    public DbSet<Quest> Quests => Set<Quest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<Learner>(learner =>
        {
            learner.Property(l => l.DisplayName).HasMaxLength(64);
        });

        modelBuilder.Entity<Track>(track =>
        {
            track.HasIndex(t => t.Slug).IsUnique();
            track.Property(t => t.Slug).HasMaxLength(64);
            track.Property(t => t.Name).HasMaxLength(64);
            track.Property(t => t.Tagline).HasMaxLength(160);
            track.Property(t => t.AccentColor).HasMaxLength(16);
            track.Property(t => t.Icon).HasMaxLength(32);
            track.HasMany(t => t.Lessons).WithOne(l => l.Track).HasForeignKey(l => l.TrackId);
        });

        modelBuilder.Entity<Lesson>(lesson =>
        {
            lesson.HasIndex(l => new { l.TrackId, l.Slug }).IsUnique();
            lesson.HasIndex(l => new { l.TrackId, l.Order }).IsUnique();
            lesson.Property(l => l.Slug).HasMaxLength(96);
            lesson.Property(l => l.Title).HasMaxLength(128);
            lesson.Property(l => l.Summary).HasMaxLength(512);
        });

        modelBuilder.Entity<LessonCompletion>(completion =>
        {
            // A lesson counts once per learner; replays are a later feature.
            completion.HasIndex(c => new { c.LearnerId, c.LessonId }).IsUnique();
            completion.HasIndex(c => c.CompletedAtUtc);
            completion.HasOne(c => c.Learner).WithMany(l => l.Completions).HasForeignKey(c => c.LearnerId);
            completion.HasOne(c => c.Lesson).WithMany().HasForeignKey(c => c.LessonId);
        });

        modelBuilder.Entity<Quest>(quest =>
        {
            quest.Property(q => q.Title).HasMaxLength(96);
            quest.Property(q => q.Description).HasMaxLength(256);
            quest.Property(q => q.Icon).HasMaxLength(32);
            quest.HasOne(q => q.Track).WithMany().HasForeignKey(q => q.TrackId);
        });
    }
}
