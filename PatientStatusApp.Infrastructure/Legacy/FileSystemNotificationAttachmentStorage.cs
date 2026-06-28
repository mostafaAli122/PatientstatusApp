using Microsoft.Extensions.Options;
using PatientStatusApp.Application.Notifications.Contracts;
using PatientStatusApp.Domain.Notifications;
using PatientStatusApp.Infrastructure.Options;

namespace PatientStatusApp.Infrastructure.Legacy;

public sealed class FileSystemNotificationAttachmentStorage(
    IOptions<NotificationAttachmentStorageOptions> options) : INotificationAttachmentStorage
{
    private readonly NotificationAttachmentStorageOptions _options = options.Value;

    public async Task SaveAsync(int notificationId, IReadOnlyList<UploadedNotificationAttachment> files, CancellationToken cancellationToken)
    {
        if (notificationId <= 0 || files.Count == 0)
            return;

        var folderPath = GetFolderPath(notificationId);
        Directory.CreateDirectory(folderPath);

        foreach (var file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var maxBytes = _options.MaxFileSizeMb * 1024 * 1024;
            if (file.Content.Length > maxBytes)
                throw new ArgumentException($"Each attachment must be {_options.MaxFileSizeMb} MB or smaller.");

            var originalName = Path.GetFileName(file.FileName ?? string.Empty);
            if (string.IsNullOrWhiteSpace(originalName))
                continue;

            var safeName = SanitizeFileName(originalName);
            var uniqueName = $"{DateTime.UtcNow.Ticks}_{safeName}";
            var fullPath = Path.Combine(folderPath, uniqueName);
            await File.WriteAllBytesAsync(fullPath, file.Content, cancellationToken);
        }
    }

    public Task<IReadOnlyList<NotificationAttachmentMetadata>> GetMetadataAsync(int notificationId, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var folderPath = GetFolderPath(notificationId);
        if (!Directory.Exists(folderPath))
            return Task.FromResult<IReadOnlyList<NotificationAttachmentMetadata>>([]);

        var files = Directory.GetFiles(folderPath)
            .OrderBy(x => x)
            .Select(path =>
            {
                var info = new FileInfo(path);
                return new NotificationAttachmentMetadata(
                    ExtractOriginalName(info.Name),
                    "application/octet-stream",
                    info.Length);
            })
            .ToList();

        return Task.FromResult<IReadOnlyList<NotificationAttachmentMetadata>>(files);
    }

    public async Task<IReadOnlyList<NotificationAttachmentContent>> GetContentsAsync(int notificationId, CancellationToken cancellationToken)
    {
        var folderPath = GetFolderPath(notificationId);
        if (!Directory.Exists(folderPath))
            return [];

        var files = Directory.GetFiles(folderPath)
            .OrderBy(x => x)
            .ToList();

        var result = new List<NotificationAttachmentContent>(files.Count);
        foreach (var fullPath in files)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var bytes = await File.ReadAllBytesAsync(fullPath, cancellationToken);
            var name = ExtractOriginalName(Path.GetFileName(fullPath));
            result.Add(new NotificationAttachmentContent(name, "application/octet-stream", bytes));
        }

        return result;
    }

    private string GetFolderPath(int notificationId)
    {
        var root = _options.RootFolder;
        if (!Path.IsPathRooted(root))
        {
            root = Path.Combine(AppContext.BaseDirectory, root);
        }

        return Path.Combine(root, notificationId.ToString());
    }

    private static string SanitizeFileName(string fileName)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        foreach (var invalidChar in invalidChars)
        {
            fileName = fileName.Replace(invalidChar, '_');
        }

        return fileName;
    }

    private static string ExtractOriginalName(string storedFileName)
    {
        if (string.IsNullOrWhiteSpace(storedFileName))
            return string.Empty;

        var firstUnderscore = storedFileName.IndexOf('_');
        if (firstUnderscore > -1 && firstUnderscore < storedFileName.Length - 1)
            return storedFileName[(firstUnderscore + 1)..];

        return storedFileName;
    }
}
