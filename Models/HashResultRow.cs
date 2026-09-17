using System.ComponentModel;
using System.Runtime.CompilerServices;
using HashDrop.Properties;

namespace HashDrop.Models;

public sealed class HashResultRow : INotifyPropertyChanged
{
    public static string Placeholder => Strings.Computing;
    public static string ErrorValue => Strings.ErrorText;

    public string FullPath { get; }
    public string FileName { get; }
    public string FileSizeText { get; }
    public string Algorithm { get; }

    private string _hashValue = Placeholder;
    public string HashValue
    {
        get => _hashValue;
        set => SetField(ref _hashValue, value);
    }

    public bool IsReady => HashValue != Placeholder && HashValue != ErrorValue;

    public HashResultRow(FileMetadata file, string algorithm)
    {
        FullPath = file.FullPath;
        FileName = file.FileName;
        FileSizeText = file.FileSizeText;
        Algorithm = algorithm;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        if (propertyName == nameof(HashValue))
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsReady)));
        }
    }
}
