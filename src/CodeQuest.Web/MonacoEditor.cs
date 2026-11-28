using Microsoft.Extensions.FileProviders;

namespace CodeQuest.Web;

/// <summary>
/// Serves the Monaco editor from <c>.monaco/&lt;version&gt;/vs</c> (fetched by the build) at <c>/lib/monaco/vs</c>.
/// When it's missing, nothing is mapped and the playground falls back to a plain text editor.
/// </summary>
internal static class MonacoEditor
{
    public static IApplicationBuilder UseMonacoEditor(this WebApplication app)
    {
        var root = Path.Combine(app.Environment.ContentRootPath, ".monaco");
        var newest = Directory.Exists(root)
            ? Directory.GetDirectories(root)
                .Where(d => File.Exists(Path.Combine(d, "vs", "loader.js")))
                .OrderByDescending(d => Version.TryParse(Path.GetFileName(d), out var v) ? v : new Version(0, 0))
                .FirstOrDefault()
            : null;

        if (newest is not null)
        {
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(newest),
                RequestPath = "/lib/monaco",
            });
        }

        return app;
    }
}
