using CodeQuest.Core.Coding;
using CodeQuest.Core.Entities;
using CodeQuest.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CodeQuest.Infrastructure.Services;

internal sealed class CodeLibraryService(IDbContextFactory<CodeQuestDbContext> dbFactory) : ICodeLibraryService
{
    public async Task<DraftView?> GetDraftAsync(string key, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await LearnerIdAsync(db, cancellationToken);
        var draft = await db.CodeDrafts.AsNoTracking().SingleOrDefaultAsync(d => d.LearnerId == learner && d.Key == key, cancellationToken);
        return draft is null ? null : new DraftView(draft.Content, DateTime.SpecifyKind(draft.UpdatedAtUtc ?? default, DateTimeKind.Utc));
    }

    public Task SaveDraftAsync(string key, string content, CancellationToken cancellationToken = default) =>
        WriteDraftAsync(key, content, overwrite: true, cancellationToken);

    public Task ImportDraftAsync(string key, string content, CancellationToken cancellationToken = default) =>
        WriteDraftAsync(key, content, overwrite: false, cancellationToken);

    public async Task DeleteDraftAsync(string key, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await LearnerIdAsync(db, cancellationToken);
        await db.CodeDrafts.Where(d => d.LearnerId == learner && d.Key == key).ExecuteDeleteAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<SnippetView>> GetSnippetsAsync(CodeLanguage language, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await LearnerIdAsync(db, cancellationToken);
        var snippets = await db.CodeSnippets.AsNoTracking()
            .Where(s => s.LearnerId == learner && s.Language == language)
            .ToListAsync(cancellationToken);
        return [.. snippets.OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
            .Select(s => new SnippetView(s.Id, s.Name, s.Language, s.Code))];
    }

    public async Task<bool> SaveSnippetAsync(string name, CodeLanguage language, string code, CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNull(code);
        name = name.Trim();
        if (name.Length > ICodeLibraryService.MaxNameLength || code.Length > ICodeLibraryService.MaxCodeLength) { return false; }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await LearnerIdAsync(db, cancellationToken);
        var snippet = await db.CodeSnippets.SingleOrDefaultAsync(s => s.LearnerId == learner && s.Language == language && s.Name == name, cancellationToken);
        if (snippet is not null)
        {
            snippet.Code = code;
        }
        else
        {
            if (await db.CodeSnippets.CountAsync(s => s.LearnerId == learner, cancellationToken) >= ICodeLibraryService.MaxSnippets) { return false; }
            db.CodeSnippets.Add(new CodeSnippet { LearnerId = learner, Name = name, Language = language, Code = code });
        }

        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task DeleteSnippetAsync(int id, CancellationToken cancellationToken = default)
    {
        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await LearnerIdAsync(db, cancellationToken);
        await db.CodeSnippets.Where(s => s.LearnerId == learner && s.Id == id).ExecuteDeleteAsync(cancellationToken);
    }

    private async Task WriteDraftAsync(string key, string content, bool overwrite, CancellationToken cancellationToken)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length > ICodeLibraryService.MaxCodeLength) { return; }

        await using var db = await dbFactory.CreateDbContextAsync(cancellationToken);
        var learner = await LearnerIdAsync(db, cancellationToken);
        var draft = await db.CodeDrafts.SingleOrDefaultAsync(d => d.LearnerId == learner && d.Key == key, cancellationToken);
        if (draft is null)
        {
            db.CodeDrafts.Add(new CodeDraft { LearnerId = learner, Key = key, Content = content });
        }
        else if (overwrite && draft.Content != content)
        {
            draft.Content = content;
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    private static async Task<int> LearnerIdAsync(CodeQuestDbContext db, CancellationToken cancellationToken) =>
        (await RewardEngine.LoadLearnerAsync(db, cancellationToken, tracking: false)).Id;
}
