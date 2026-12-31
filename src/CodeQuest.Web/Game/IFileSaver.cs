using Microsoft.JSInterop;

namespace CodeQuest.Web.Game;

/// <summary>Hands the learner a file. A browser downloads it; the iPhone app opens the share sheet.</summary>
public interface IFileSaver
{
    Task SaveAsync(string name, byte[] contents);
}

public sealed class BrowserFileSaver(IJSRuntime js) : IFileSaver
{
    public async Task SaveAsync(string name, byte[] contents)
    {
        await using var module = await js.InvokeAsync<IJSObjectReference>("import", "./js/backup.js");
        await module.InvokeVoidAsync("download", name, contents);
    }
}
