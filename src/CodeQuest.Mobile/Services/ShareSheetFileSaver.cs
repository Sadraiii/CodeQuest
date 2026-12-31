using CodeQuest.Web.Game;

namespace CodeQuest.Mobile.Services;

/// <summary>A web view can't download, so the file goes to the share sheet: Save to Files, AirDrop, Mail and so on.</summary>
public sealed class ShareSheetFileSaver : IFileSaver
{
    public async Task SaveAsync(string name, byte[] contents)
    {
        // The cache folder, which isn't backed up and which iOS empties by itself.
        var path = Path.Combine(FileSystem.CacheDirectory, name);
        await File.WriteAllBytesAsync(path, contents);
        await MainThread.InvokeOnMainThreadAsync(() =>
            Share.Default.RequestAsync(new ShareFileRequest(name, new ShareFile(path, "application/json"))));
    }
}
