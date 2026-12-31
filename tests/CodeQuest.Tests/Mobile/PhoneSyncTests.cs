using CodeQuest.Core.Entities;
using CodeQuest.Core.Game;
using CodeQuest.Core.Learning;
using CodeQuest.Core.Phone;
using CodeQuest.Infrastructure.Data;
using CodeQuest.Mobile.Services;
using CodeQuest.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Tests.Mobile;

public class PhoneSyncTests
{
    private static readonly FixedTimeProvider Clock = new(new DateTimeOffset(2026, 11, 28, 15, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task State_follows_the_learner()
    {
        var cancel = TestContext.Current.CancellationToken;
        await using var db = await TestDatabase.CreateAsync(demoProgress: false, Clock);
        var service = db.Get<IPhoneStateService>();

        var fresh = await service.GetAsync(cancel);
        Assert.False(fresh.HasHero);
        Assert.Equal(0, fresh.Streak);
        Assert.Null(fresh.StreakEnds);
        Assert.Equal(1, fresh.NextLesson?.Index);
        Assert.Equal($"/learn/{fresh.NextLesson!.RegionSlug}/", fresh.NextLesson.Route[..(8 + fresh.NextLesson.RegionSlug.Length)]);
        Assert.NotEmpty(fresh.Quests);

        await db.Get<IHeroService>().CreateHeroAsync("Robin", HeroClass.CodeMage, cancel);
        var factory = db.Get<IDbContextFactory<CodeQuestDbContext>>();
        await using (var context = await factory.CreateDbContextAsync(cancel))
        {
            var learner = await context.Learners.SingleAsync(cancel);
            learner.CurrentStreak = 4;
            learner.LastActiveOn = new DateOnly(2026, 11, 27);
            learner.StreakFreezes = 2;
            await context.SaveChangesAsync(cancel);
        }

        var state = await service.GetAsync(cancel);
        Assert.True(state.HasHero);
        Assert.Equal(4, state.Streak);
        Assert.False(state.PractisedToday);
        Assert.Equal(new DateOnly(2026, 11, 30), state.StreakEnds);
    }

    [Fact]
    public async Task Turning_a_reminder_on_needs_permission_and_progress_is_published()
    {
        await using var db = await TestDatabase.CreateAsync(demoProgress: true, Clock);
        var phone = new FakePhone { Allows = false };
        using var sync = new PhoneSync(
            db.Get<IServiceScopeFactory>(), new AppDatabase(db.Get<IDbContextFactory<CodeQuestDbContext>>()), phone, phone, Clock);
        var daily = ReminderChoices.Off with { Daily = true };

        Assert.False(await sync.ChooseAsync(daily));
        Assert.Equal(ReminderChoices.Off, phone.Reminders);

        phone.Allows = true;
        Assert.True(await sync.ChooseAsync(daily));

        Assert.Equal(daily, phone.Reminders);
        Assert.NotEmpty(phone.Scheduled);
        Assert.Contains("\"version\":1", Assert.Single(phone.Widgets), StringComparison.Ordinal);

        // Unchanged data doesn't redraw the widgets.
        await sync.SyncAsync();
        Assert.Single(phone.Widgets);
    }

    [Fact]
    public void A_link_waits_until_it_is_taken_and_outside_addresses_are_dropped()
    {
        AppLinks.Open("//example.com");
        Assert.Null(AppLinks.Take());

        AppLinks.Open("/review");
        Assert.Equal("/review", AppLinks.Take());
        Assert.Null(AppLinks.Take());
    }

    private sealed class FakePhone : IAppShell, IPhoneSystem
    {
        public bool Allows { get; set; }
        public IReadOnlyList<Reminder> Scheduled { get; private set; } = [];
        public List<string> Widgets { get; } = [];

        public string? SavedLanguage { get; set; }
        public string Theme { get; set; } = "auto";
        public ReminderChoices Reminders { get; set; } = ReminderChoices.Off;
        public void PrintPage() { }

        public Task<bool> RequestPermissionAsync() => Task.FromResult(Allows);
        public Task<bool> IsDeniedAsync() => Task.FromResult(!Allows);
        public Task ScheduleAsync(IReadOnlyList<Reminder> reminders)
        {
            Scheduled = reminders;
            return Task.CompletedTask;
        }

        public void PublishWidget(string json) => Widgets.Add(json);
        public IDisposable KeepAwake() => new MemoryStream();
    }
}
