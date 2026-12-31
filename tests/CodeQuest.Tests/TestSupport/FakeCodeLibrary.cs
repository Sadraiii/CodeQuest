using CodeQuest.Core.Coding;

namespace CodeQuest.Tests.TestSupport;

/// <summary>Drafts in memory, for components that keep the learner's work.</summary>
public sealed class FakeCodeLibrary : ICodeLibraryService
{
    public Dictionary<string, string> Drafts { get; } = [];

    public Task<DraftView?> GetDraftAsync(string key, CancellationToken cancellationToken = default) =>
        Task.FromResult(Drafts.TryGetValue(key, out var content) ? new DraftView(content, DateTime.UtcNow) : null);

    public Task SaveDraftAsync(string key, string content, CancellationToken cancellationToken = default)
    {
        Drafts[key] = content;
        return Task.CompletedTask;
    }

    public Task ImportDraftAsync(string key, string content, CancellationToken cancellationToken = default)
    {
        Drafts.TryAdd(key, content);
        return Task.CompletedTask;
    }

    public Task DeleteDraftAsync(string key, CancellationToken cancellationToken = default)
    {
        Drafts.Remove(key);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<SnippetView>> GetSnippetsAsync(CodeLanguage language, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<SnippetView>>([]);

    public Task<bool> SaveSnippetAsync(string name, CodeLanguage language, string code, CancellationToken cancellationToken = default) => Task.FromResult(true);

    public Task DeleteSnippetAsync(int id, CancellationToken cancellationToken = default) => Task.CompletedTask;
}
