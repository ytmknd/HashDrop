using System.Globalization;
using System.Resources;

namespace HashDrop.Properties;

public static class Strings
{
    private static readonly ResourceManager ResourceManager =
        new("HashDrop.Properties.Strings", typeof(Strings).Assembly);

    public static string WindowTitle => Get("WindowTitle");
    public static string AlgorithmsLabel => Get("AlgorithmsLabel");
    public static string ClearButton => Get("ClearButton");
    public static string DropHint => Get("DropHint");
    public static string ListTooltip => Get("ListTooltip");
    public static string FileNameHeader => Get("FileNameHeader");
    public static string SizeHeader => Get("SizeHeader");
    public static string HashHeader => Get("HashHeader");
    public static string CopyButton => Get("CopyButton");
    public static string Computing => Get("Computing");
    public static string ErrorText => Get("ErrorText");
    public static string StatusReady => Get("StatusReady");
    public static string StatusSelectAlgorithm => Get("StatusSelectAlgorithm");

    public static string StatusCompleted(string fileName) =>
        string.Format(CultureInfo.CurrentUICulture, Get("StatusCompleted"), fileName);

    public static string StatusCopied(string value) =>
        string.Format(CultureInfo.CurrentUICulture, Get("StatusCopied"), value);

    public static string StatusFolderReadError(string message) =>
        string.Format(CultureInfo.CurrentUICulture, Get("StatusFolderReadError"), message);

    public static string StatusFileError(string fileName, string message) =>
        string.Format(CultureInfo.CurrentUICulture, Get("StatusFileError"), fileName, message);

    private static string Get(string key) =>
        ResourceManager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
}
