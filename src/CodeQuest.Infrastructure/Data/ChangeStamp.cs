using CodeQuest.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CodeQuest.Infrastructure.Data;

/// <summary>Notes the time on every new or changed <see cref="IChangeTracked"/> row as it is saved.</summary>
internal sealed class ChangeStamp(TimeProvider time) : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        Stamp(eventData.Context);
        return result;
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        Stamp(eventData.Context);
        return ValueTask.FromResult(result);
    }

    private void Stamp(DbContext? context)
    {
        if (context is null) { return; }

        var now = time.GetUtcNow().UtcDateTime;
        foreach (var entry in context.ChangeTracker.Entries<IChangeTracked>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified) { entry.Entity.UpdatedAtUtc = now; }
        }
    }
}
