using System.IO;

namespace HashDrop.Models;

public sealed class FileMetadata
{
    public string FullPath { get; }
    public string FileName { get; }
    public string FileSizeText { get; }

    public FileMetadata(string fullPath)
    {
        FullPath = fullPath;
        FileName = Path.GetFileName(fullPath);
        try
        {
            FileSizeText = FormatSize(new FileInfo(fullPath).Length);
        }
        catch
        {
            FileSizeText = "-";
        }
    }

    private static string FormatSize(long bytes)
    {
        string[] units = { "B", "KB", "MB", "GB", "TB" };
        double size = bytes;
        int unitIndex = 0;
        while (size >= 1024 && unitIndex < units.Length - 1)
        {
            size /= 1024;
            unitIndex++;
        }
        return $"{size:0.##} {units[unitIndex]}";
    }
}
