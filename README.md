# AlgorithmVisualizer

Windows Forms (.NET) app.

## Prerequisites

- Windows
- .NET SDK (the project targets `net10.0-windows`)
  - Check: `dotnet --info`

## Build + Run (command line)

From the repository root (the folder that contains `AlgorithmVisualizer.csproj`):

```powershell
# 1) Restore NuGet packages

dotnet restore .\AlgorithmVisualizer.csproj

# 2) Build (Debug)

dotnet build .\AlgorithmVisualizer.csproj -c Debug

# 3) Run

dotnet run --project .\AlgorithmVisualizer.csproj -c Debug
```

## Run the built executable

After a successful build, the executable is located at:

- `bin\Debug\net10.0-windows\AlgorithmVisualizer.exe`

You can launch it directly (PowerShell):

```powershell
.\bin\Debug\net10.0-windows\AlgorithmVisualizer.exe
```

## Visual Studio

1. Open `AlgorithmVisualizer.slnx` (or open the folder in Visual Studio).
2. Right-click the project **AlgorithmVisualizer** 7 **Restore NuGet Packages** (if needed).
3. Build 7 **Build Solution**.
4. Run 7 **Start Debugging (F5)**.

## Troubleshooting

### "Unable to start program ... AlgorithmVisualizer.exe. The system cannot find the file specified."

This usually means the app was not built yet (or the build failed), so the `.exe` was never produced.

Fix:

```powershell
dotnet restore .\AlgorithmVisualizer.csproj

dotnet build .\AlgorithmVisualizer.csproj -c Debug
```

Then confirm the output exists:

```powershell
dir .\bin\Debug\net10.0-windows
```
