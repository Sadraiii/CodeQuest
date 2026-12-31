namespace CodeQuest.Core.Coding;

public sealed record DraftView(string Content, DateTime SavedAtUtc);

public sealed record SnippetView(int Id, string Name, CodeLanguage Language, string Code);

/// <summary>The learner's own code: drafts that are kept as they type, and snippets they saved by name.</summary>
public interface ICodeLibraryService
{
    const int MaxNameLength = 60;
    const int MaxCodeLength = 20_000;
    const int MaxSnippets = 100;

    Task<DraftView?> GetDraftAsync(string key, CancellationToken cancellationToken = default);

    Task SaveDraftAsync(string key, string content, CancellationToken cancellationToken = default);

    /// <summary>For drafts the browser kept before there was a database for them: never overwrites one.</summary>
    Task ImportDraftAsync(string key, string content, CancellationToken cancellationToken = default);

    Task DeleteDraftAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>The snippets in one language, by name.</summary>
    Task<IReadOnlyList<SnippetView>> GetSnippetsAsync(CodeLanguage language, CancellationToken cancellationToken = default);

    /// <summary>Saves under a name, replacing the snippet that has it. False when there is no room for another.</summary>
    Task<bool> SaveSnippetAsync(string name, CodeLanguage language, string code, CancellationToken cancellationToken = default);

    Task DeleteSnippetAsync(int id, CancellationToken cancellationToken = default);
}
