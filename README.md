# HashDrop

A lightweight Windows desktop app that computes file hashes by drag and drop.
Drop one or more files (or a whole folder) onto the window and HashDrop
calculates MD5, SHA1, SHA256, SHA384, and SHA512 hashes, grouped by
algorithm so values for multiple files are easy to compare side by side.

## Features

- Drag and drop files or folders (folders are scanned recursively)
- Compute MD5 / SHA1 / SHA256 / SHA384 / SHA512 (toggle which ones to run)
- Multiple files at once, hashed concurrently
- Results grouped by algorithm for easy comparison across files
- One-click copy of any hash value to the clipboard
- UI language follows the OS: Japanese on Japanese Windows, English otherwise

## Requirements

- Windows 10/11
- [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0)
  (not required if you use the self-contained release build, see below)

## Getting Started (from source)

```powershell
dotnet build HashDrop.slnx
dotnet run --project HashDrop.csproj
```

## Building a Release

Framework-dependent build:

```powershell
dotnet publish HashDrop.csproj -c Release -r win-x64 --self-contained false -o publish\win-x64-fx
```

Self-contained, single-file build (no .NET runtime install required on the
target machine):

```powershell
dotnet publish HashDrop.csproj -c Release -r win-x64 --self-contained true `
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true `
  -o publish\win-x64
```

The resulting `HashDrop.exe` can be copied to and run on any compatible
Windows machine.

## Project Structure

```
HashDrop.csproj        Project file
MainWindow.xaml(.cs)   Main window: drag/drop, results list, toolbar
Models/                FileMetadata, HashResultRow (data shown in the UI)
Services/               HashComputer (single-pass multi-algorithm hashing)
Properties/             Localized UI strings (Strings.resx / Strings.ja.resx)
Assets/                 Application icon
```

## License

Released under the [MIT License](LICENSE).
