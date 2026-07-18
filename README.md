# App-Killer

A fast, system-tray utility for Windows that lets you instantly forcefully close any running application by simply clicking on its window. It acts similar to the classic Linux `xkill` tool.

## Features

- **Sniper Mode**: Highlights windows in red on hover to let you target precisely.
- **One-Click Kill**: Force-close misbehaving applications instantly.
- **System Tray Integration**: Quietly lives in your tray without cluttering the taskbar.

## How to Use

1. **Launch**: Start `AppKiller.exe`. It will appear as an icon in your system tray (near the system clock).
2. **Activate Sniper Mode**: Click the tray icon once.
3. **Target**: Move your mouse over the application you wish to terminate. A thick red border will appear around the window to indicate your target.
4. **Kill**: Left-click to forcefully terminate the highlighted application. 
5. **Cancel**: If you change your mind, right-click anywhere or press the `ESC` key to cancel Sniper Mode.

## Building the Project

Ensure you have the [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) installed.

### Using Scripts
- **Build**: Double-click the `build.cmd` script in the root directory. This will compile the application and output the release build to a `dist` folder.
- **Clean**: Double-click the `clean.cmd` script to clear out all build artifacts (`bin`, `obj`, `dist`).

### Using CLI
```cmd
cd AppKiller
dotnet publish -c Release -o ..\dist
```
The executable `AppKiller.exe` will be located in the `dist` directory.
