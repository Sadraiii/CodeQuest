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
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Boss> Bosses => Set<Boss>();
    public DbSet<BossVictory> BossVictories => Set<BossVictory>();
    public DbSet<Item> Items => Set<Item>();
    public DbSet<InventoryItem> Inventory => Set<InventoryItem>();
    public DbSet<Achievement> Achievements => Set<Achievement>();
    public DbSet<LearnerAchievement> LearnerAchievements => Set<LearnerAchievement>();
    public DbSet<QuestClaim> QuestClaims => Set<QuestClaim>();
    public DbSet<RewardEntry> Rewards => Set<RewardEntry>();
    public DbSet<LessonProgress> LessonProgress => Set<LessonProgress>();
    public DbSet<ReviewCard> ReviewCards => Set<ReviewCard>();
    public DbSet<ChallengeProgress> ChallengeProgress => Set<ChallengeProgress>();
    public DbSet<ChestClaim> ChestClaims => Set<ChestClaim>();
    public DbSet<IssuedCertificate> Certificates => Set<IssuedCertificate>();
    public DbSet<AnswerAttempt> Attempts => Set<AnswerAttempt>();
    public DbSet<SavedLesson> SavedLessons => Set<SavedLesson>();
    public DbSet<Placement> Placements => Set<Placement>();
    public DbSet<CodeDraft> CodeDrafts => Set<CodeDraft>();
    public DbSet<CodeSnippet> CodeSnippets => Set<CodeSnippet>();
    public DbSet<Equipment> Equipment => Set<Equipment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        modelBuilder.Entity<Learner>(learner =>
        {
            learner.Property(l => l.DisplayName).HasMaxLength(64);
            learner.HasOne(l => l.EquippedTitle).WithMany().HasForeignKey(l => l.EquippedTitleId).OnDelete(DeleteBehavior.SetNull);
            learner.HasOne(l => l.EquippedFrame).WithMany().HasForeignKey(l => l.EquippedFrameId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Track>(track =>
        {
            track.HasIndex(t => t.Slug).IsUnique();
            track.Property(t => t.Slug).HasMaxLength(64);
            track.Property(t => t.Name).HasMaxLength(64);
            track.Property(t => t.Tagline).HasMaxLength(160);
            track.Property(t => t.AccentColor).HasMaxLength(16);
            track.Property(t => t.Icon).HasMaxLength(32);
            track.Property(t => t.Region).HasMaxLength(64);
            track.Property(t => t.RegionLore).HasMaxLength(256);
            track.HasMany(t => t.Lessons).WithOne(l => l.Track).HasForeignKey(l => l.TrackId);
        });

        modelBuilder.Entity<Lesson>(lesson =>
        {
            lesson.HasIndex(l => new { l.TrackId, l.Slug }).IsUnique();
            lesson.HasIndex(l => new { l.TrackId, l.Order }).IsUnique();
            lesson.Property(l => l.Slug).HasMaxLength(96);
            lesson.Property(l => l.Title).HasMaxLength(128);
            lesson.Property(l => l.Summary).HasMaxLength(512);
            lesson.HasOne(l => l.Question).WithOne(q => q.Lesson).HasForeignKey<Question>(q => q.LessonId);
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
            quest.HasIndex(q => q.Slug).IsUnique();
            quest.Property(q => q.Slug).HasMaxLength(64);
            quest.Property(q => q.Title).HasMaxLength(96);
            quest.Property(q => q.Description).HasMaxLength(256);
            quest.Property(q => q.Icon).HasMaxLength(32);
            quest.Property(q => q.Story).HasMaxLength(256);
            quest.HasOne(q => q.Track).WithMany().HasForeignKey(q => q.TrackId);
        });

        modelBuilder.Entity<Question>(question =>
        {
            question.Property(q => q.Prompt).HasMaxLength(512);
            question.Property(q => q.Code).HasMaxLength(1024);
            question.Property(q => q.Hint).HasMaxLength(512);
            question.Property(q => q.Explanation).HasMaxLength(1024);
            // Options are a primitive collection, stored as a JSON array in one column.
        });

        modelBuilder.Entity<Boss>(boss =>
        {
            boss.HasIndex(b => b.Slug).IsUnique();
            boss.Property(b => b.Slug).HasMaxLength(64);
            boss.Property(b => b.Name).HasMaxLength(96);
            boss.Property(b => b.Epithet).HasMaxLength(128);
            boss.Property(b => b.Lore).HasMaxLength(512);
            boss.HasOne(b => b.Track).WithMany().HasForeignKey(b => b.TrackId);
            boss.HasOne(b => b.LootItem).WithMany().HasForeignKey(b => b.LootItemId);
        });

        modelBuilder.Entity<BossVictory>(victory =>
        {
            victory.HasIndex(v => new { v.LearnerId, v.BossId });
            victory.HasOne<Learner>().WithMany().HasForeignKey(v => v.LearnerId);
            victory.HasOne(v => v.Boss).WithMany().HasForeignKey(v => v.BossId);
        });

        modelBuilder.Entity<Item>(item =>
        {
            item.HasIndex(i => i.Slug).IsUnique();
            item.Property(i => i.Slug).HasMaxLength(64);
            item.Property(i => i.Name).HasMaxLength(64);
            item.Property(i => i.Description).HasMaxLength(256);
            item.Property(i => i.Value).HasMaxLength(64);
        });

        modelBuilder.Entity<InventoryItem>(owned =>
        {
            owned.HasIndex(i => new { i.LearnerId, i.ItemId }).IsUnique();
            owned.HasOne<Learner>().WithMany().HasForeignKey(i => i.LearnerId);
            owned.HasOne(i => i.Item).WithMany().HasForeignKey(i => i.ItemId);
        });

        modelBuilder.Entity<Achievement>(achievement =>
        {
            achievement.HasIndex(a => a.Slug).IsUnique();
            achievement.Property(a => a.Slug).HasMaxLength(64);
            achievement.Property(a => a.Name).HasMaxLength(64);
            achievement.Property(a => a.Description).HasMaxLength(256);
            achievement.Property(a => a.Icon).HasMaxLength(32);
        });

        modelBuilder.Entity<LearnerAchievement>(unlocked =>
        {
            unlocked.HasIndex(a => new { a.LearnerId, a.AchievementId }).IsUnique();
            unlocked.HasOne<Learner>().WithMany().HasForeignKey(a => a.LearnerId);
            unlocked.HasOne(a => a.Achievement).WithMany().HasForeignKey(a => a.AchievementId);
        });

        modelBuilder.Entity<QuestClaim>(claim =>
        {
            claim.HasIndex(c => new { c.LearnerId, c.QuestId, c.ClaimedOn }).IsUnique();
            claim.HasOne<Learner>().WithMany().HasForeignKey(c => c.LearnerId);
            claim.HasOne(c => c.Quest).WithMany().HasForeignKey(c => c.QuestId);
        });

        modelBuilder.Entity<RewardEntry>(entry =>
        {
            entry.HasIndex(e => new { e.LearnerId, e.AtUtc });
            entry.HasIndex(e => e.GlobalId).IsUnique();
            entry.Property(e => e.SourceKey).HasMaxLength(160);
            entry.Property(e => e.Description).HasMaxLength(160);
            entry.HasOne<Learner>().WithMany().HasForeignKey(e => e.LearnerId);
        });

        modelBuilder.Entity<LessonProgress>(progress =>
        {
            progress.HasIndex(p => new { p.LearnerId, p.LessonId }).IsUnique();
            progress.HasOne<Learner>().WithMany().HasForeignKey(p => p.LearnerId);
            progress.HasOne(p => p.Lesson).WithMany().HasForeignKey(p => p.LessonId);
        });

        modelBuilder.Entity<ReviewCard>(card =>
        {
            card.HasIndex(c => new { c.LearnerId, c.QuestionId }).IsUnique();
            card.HasIndex(c => new { c.LearnerId, c.DueOn });
            card.HasOne<Learner>().WithMany().HasForeignKey(c => c.LearnerId);
            card.HasOne(c => c.Question).WithMany().HasForeignKey(c => c.QuestionId);
        });

        modelBuilder.Entity<ChallengeProgress>(progress =>
        {
            progress.HasIndex(p => new { p.LearnerId, p.ChallengeSlug }).IsUnique();
            progress.Property(p => p.ChallengeSlug).HasMaxLength(80);
            progress.HasOne<Learner>().WithMany().HasForeignKey(p => p.LearnerId);
        });

        modelBuilder.Entity<SavedLesson>(saved =>
        {
            saved.HasIndex(s => new { s.LearnerId, s.TrackSlug, s.LessonSlug }).IsUnique();
            saved.Property(s => s.TrackSlug).HasMaxLength(64);
            saved.Property(s => s.LessonSlug).HasMaxLength(64);
            saved.HasOne<Learner>().WithMany().HasForeignKey(s => s.LearnerId);
        });

        modelBuilder.Entity<Placement>(placement =>
        {
            placement.HasIndex(p => new { p.LearnerId, p.TrackSlug }).IsUnique();
            placement.Property(p => p.TrackSlug).HasMaxLength(64);
            placement.Property(p => p.LessonSlug).HasMaxLength(64);
            placement.HasOne<Learner>().WithMany().HasForeignKey(p => p.LearnerId);
        });

        modelBuilder.Entity<CodeDraft>(draft =>
        {
            draft.HasIndex(d => new { d.LearnerId, d.Key }).IsUnique();
            draft.Property(d => d.Key).HasMaxLength(96);
            draft.HasOne<Learner>().WithMany().HasForeignKey(d => d.LearnerId);
        });

        modelBuilder.Entity<CodeSnippet>(snippet =>
        {
            snippet.HasIndex(s => new { s.LearnerId, s.Language, s.Name }).IsUnique();
            snippet.Property(s => s.Name).HasMaxLength(60);
            snippet.HasOne<Learner>().WithMany().HasForeignKey(s => s.LearnerId);
        });

        modelBuilder.Entity<Equipment>(worn =>
        {
            worn.HasIndex(e => new { e.LearnerId, e.HeroClass, e.Slot }).IsUnique();
            worn.Property(e => e.Key).HasMaxLength(64);
            worn.HasOne<Learner>().WithMany(l => l.Equipment).HasForeignKey(e => e.LearnerId);
            worn.HasOne(e => e.Item).WithMany().HasForeignKey(e => e.ItemId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ChestClaim>(chest =>
        {
            chest.HasIndex(c => new { c.LearnerId, c.TrackId, c.Chapter }).IsUnique();
            chest.HasOne<Learner>().WithMany().HasForeignKey(c => c.LearnerId);
        });

        modelBuilder.Entity<AnswerAttempt>(attempt =>
        {
            attempt.HasIndex(a => new { a.LearnerId, a.AtUtc });
            attempt.HasIndex(a => new { a.LearnerId, a.ContentKey });
            attempt.Property(a => a.ContentKey).HasMaxLength(192);
            attempt.HasOne<Learner>().WithMany().HasForeignKey(a => a.LearnerId);
        });

        modelBuilder.Entity<IssuedCertificate>(certificate =>
        {
            certificate.HasIndex(c => c.CertificateId).IsUnique();
            certificate.HasIndex(c => new { c.LearnerId, c.TrackSlug }).IsUnique();
            certificate.Property(c => c.CertificateId).HasMaxLength(32);
            certificate.Property(c => c.TrackSlug).HasMaxLength(64);
            certificate.Property(c => c.LearnerName).HasMaxLength(64);
            certificate.Property(c => c.BossSlug).HasMaxLength(64);
            certificate.HasOne<Learner>().WithMany().HasForeignKey(c => c.LearnerId);
        });
    }
}
