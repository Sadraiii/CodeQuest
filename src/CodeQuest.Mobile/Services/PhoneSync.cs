using CodeQuest.Core.Localization;
using CodeQuest.Core.Phone;
using Microsoft.Extensions.DependencyInjection;

namespace CodeQuest.Mobile.Services;

/// <summary>
/// Keeps the reminders and widgets in step with the app. Called when progress, language or the choices
/// change, and when the app comes to the front or leaves it.
/// </summary>
public sealed class PhoneSync(
    IServiceScopeFactory scopes, AppDatabase database, IAppShell shell, IPhoneSystem system, TimeProvider time) : IDisposable
{
    private readonly SemaphoreSlim gate = new(1, 1);
    private string? published;

    public ReminderChoices Choices => shell.Reminders;

    public Task<bool> IsDeniedAsync() => system.IsDeniedAsync();

    /// <returns><see langword="false"/> if a reminder was turned on and iOS doesn't allow notifications.</returns>
    public async Task<bool> ChooseAsync(ReminderChoices choices)
    {
        ArgumentNullException.ThrowIfNull(choices);
        var turnsOn = (choices.Daily && !Choices.Daily) || (choices.Cards && !Choices.Cards);
        if (turnsOn && !await system.RequestPermissionAsync()) { return false; }

        shell.Reminders = choices;
        await SyncAsync();
        return true;
    }

    public async Task SyncAsync()
    {
        var id = Environment.TickCount64 % 100000; // TEMPORARY trace
        void Trace(string step) => Console.WriteLine($"SYNCTRACE {id} {step} thread={Environment.CurrentManagedThreadId} context={SynchronizationContext.Current?.GetType().Name}");
        Trace("enter");
        using var awake = system.KeepAwake();
        Trace("wait gate");
        await gate.WaitAsync();
        Trace("got gate");
        try
        {
            await database.Ready;
            Trace("database ready");
            var state = await Task.Run(async () =>
            {
                await using var scope = scopes.CreateAsyncScope();
                return await scope.ServiceProvider.GetRequiredService<IPhoneStateService>().GetAsync();
            });

            Trace("state read");
            var now = time.GetLocalNow().DateTime;
            var json = WidgetSnapshot.ToJson(state, DateOnly.FromDateTime(now), Lang.Current);
            if (json != published)
            {
                system.PublishWidget(json);
                published = json;
            }

            Trace("published");
            await system.ScheduleAsync(ReminderPlanner.Plan(state, Choices, now));
            Trace("scheduled");
        }
#pragma warning disable CA1031 // reminders and widgets are extras: failing to update them mustn't stop the app
        catch (Exception error)
#pragma warning restore CA1031
        {
            Console.WriteLine(error);
        }
        finally
        {
            gate.Release();
        }
    }

    public void Dispose() => gate.Dispose();
}
