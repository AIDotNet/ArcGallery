using System.Runtime.InteropServices.JavaScript;

namespace TKCode.Arc.Gallery.Browser;

/// <summary>Triggers a browser Blob file download for exported anti-forgery contributor card PNGs.</summary>
internal static partial class BrowserFileDownload
{
    public static Task<bool> SavePngAsync(string fileName, byte[] bytes) =>
        Task.FromResult(Download(fileName, bytes));

    [JSImport("download", "arc-files")]
    private static partial bool Download(string fileName, byte[] bytes);
}
