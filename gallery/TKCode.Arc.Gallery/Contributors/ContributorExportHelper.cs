using Avalonia.Controls;
using Avalonia.Platform.Storage;

namespace TKCode.Arc.Gallery.Contributors;

/// <summary>Cross-platform PNG export and picker helpers (Desktop StorageProvider + Browser Blob download).</summary>
internal static class ContributorExportHelper
{
    private static readonly FilePickerFileType s_pngType = new("PNG Image")
    {
        Patterns = ["*.png"],
        MimeTypes = ["image/png"],
    };

    public static async Task<bool> SavePngAsync(Control host, string suggestedFileName, byte[] pngBytes)
    {
        if (ContributorDataStore.BrowserDownloadHandler is { } browserDownload)
        {
            return await browserDownload(suggestedFileName, pngBytes);
        }

        var top = TopLevel.GetTopLevel(host);
        if (top?.StorageProvider is not { CanSave: true } storage)
        {
            return false;
        }

        var file = await storage.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            SuggestedFileName = suggestedFileName,
            DefaultExtension = "png",
            FileTypeChoices = [s_pngType],
        });
        if (file is null)
        {
            return false;
        }

        await using var stream = await file.OpenWriteAsync();
        await stream.WriteAsync(pngBytes);
        await stream.FlushAsync();
        return true;
    }

    public static async Task<(string FileName, byte[] Bytes)?> PickPngAsync(Control host)
    {
        var top = TopLevel.GetTopLevel(host);
        if (top?.StorageProvider is not { CanOpen: true } storage)
        {
            return null;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            AllowMultiple = false,
            FileTypeFilter = [s_pngType],
        });
        if (files.Count == 0)
        {
            return null;
        }

        await using var stream = await files[0].OpenReadAsync();
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        return (files[0].Name, ms.ToArray());
    }
}
