## List Studio

The original PowerShell Windows Forms app is preserved as [Form.ps1](./Form.ps1).
The WinUI 3 version is in `ListStudio.WinUI`.

### Run

On Windows 10 version 2004 (build 19041) or later, with the .NET 10 SDK and
Windows App SDK 2.7 runtime installed, run:

```powershell
dotnet run --project .\ListStudio.WinUI\ListStudio.WinUI.csproj
```

List Studio supports sorting, SQL value formatting, duplicate and unique-value
filtering, counting, text search, and clipboard paste/copy.
