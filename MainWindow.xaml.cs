using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using HashDrop.Models;
using HashDrop.Properties;
using HashDrop.Services;

namespace HashDrop;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public ObservableCollection<HashResultRow> Rows { get; } = new();

    private bool _useMD5 = true;
    public bool UseMD5 { get => _useMD5; set => SetField(ref _useMD5, value); }

    private bool _useSHA1 = true;
    public bool UseSHA1 { get => _useSHA1; set => SetField(ref _useSHA1, value); }

    private bool _useSHA256 = true;
    public bool UseSHA256 { get => _useSHA256; set => SetField(ref _useSHA256, value); }

    private bool _useSHA384;
    public bool UseSHA384 { get => _useSHA384; set => SetField(ref _useSHA384, value); }

    private bool _useSHA512 = true;
    public bool UseSHA512 { get => _useSHA512; set => SetField(ref _useSHA512, value); }

    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;

        var resultsView = (CollectionViewSource)FindResource("ResultsView");
        resultsView.Source = Rows;
    }

    private void Window_DragEnter(object sender, DragEventArgs e) => UpdateDragEffect(e);

    private void Window_DragOver(object sender, DragEventArgs e) => UpdateDragEffect(e);

    private static void UpdateDragEffect(DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        e.Handled = true;
    }

    private async void Window_Drop(object sender, DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;

        var paths = (string[])e.Data.GetData(DataFormats.FileDrop)!;
        var files = new List<string>();
        foreach (var path in paths)
        {
            if (Directory.Exists(path))
            {
                try
                {
                    files.AddRange(Directory.EnumerateFiles(path, "*", SearchOption.AllDirectories));
                }
                catch (Exception ex)
                {
                    StatusText.Text = Strings.StatusFolderReadError(ex.Message);
                }
            }
            else if (File.Exists(path))
            {
                files.Add(path);
            }
        }

        if (files.Count == 0) return;

        var algorithms = BuildAlgorithmList();
        if (algorithms.Count == 0)
        {
            StatusText.Text = Strings.StatusSelectAlgorithm;
            return;
        }

        foreach (var path in files)
        {
            var file = new FileMetadata(path);
            var rows = algorithms.Select(a => new HashResultRow(file, a.Name)).ToList();
            foreach (var row in rows) Rows.Add(row);
            _ = ProcessFileAsync(file, algorithms, rows);
        }
    }

    private List<(string Name, Func<HashAlgorithm> Factory)> BuildAlgorithmList()
    {
        var list = new List<(string, Func<HashAlgorithm>)>();
        if (UseMD5) list.Add(("MD5", MD5.Create));
        if (UseSHA1) list.Add(("SHA1", SHA1.Create));
        if (UseSHA256) list.Add(("SHA256", SHA256.Create));
        if (UseSHA384) list.Add(("SHA384", SHA384.Create));
        if (UseSHA512) list.Add(("SHA512", SHA512.Create));
        return list;
    }

    private async Task ProcessFileAsync(FileMetadata file, List<(string Name, Func<HashAlgorithm> Factory)> algorithms, List<HashResultRow> rows)
    {
        try
        {
            var result = await HashComputer.ComputeAsync(file.FullPath, algorithms);
            foreach (var row in rows)
            {
                if (result.TryGetValue(row.Algorithm, out var hash)) row.HashValue = hash;
            }
            StatusText.Text = Strings.StatusCompleted(file.FileName);
        }
        catch (Exception ex)
        {
            foreach (var row in rows) row.HashValue = HashResultRow.ErrorValue;
            StatusText.Text = Strings.StatusFileError(file.FileName, ex.Message);
        }
    }

    private void ClearButton_Click(object sender, RoutedEventArgs e) => Rows.Clear();

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: HashResultRow row } || !row.IsReady) return;

        Clipboard.SetText(row.HashValue);
        StatusText.Text = Strings.StatusCopied(row.HashValue);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (Equals(field, value)) return;
        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
