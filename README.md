<p align="center">
  <img src="Assets/app.png" alt="TTTGame2 Icon" width="128" height="128" />
</p>

<h1 align="center">TTTGame2</h1>

<p align="center">
  A lightweight Windows Tic-Tac-Toe desktop game (WinForms, .NET Framework 4.6.1) featuring both a clickable graphical board and reusable pattern-based game logic.
</p>

## Features

- **Classic 3×3 Tic-Tac-Toe** — Two-player turn-based gameplay (**X** vs **O**) with instant win and draw detection.
- **Pattern-Based Win Checking** — Detects horizontal, vertical, and diagonal winning combinations and tracks the winning cell indices.
- **Desktop GUI** — Clean, fixed-size Windows Forms interface built directly on top of the core `TTTGame` engine.
- **Reusable Game Core** — Includes both GUI (`GuiTTTGame`) and console/ASCII (`AsciiTTTGame`) front-end classes sharing the same `TTTGame` and `Pattern` logic.
- **Instant Reset** — Start a fresh round cleanly at any time with full board and state reset.

## Requirements

- **OS:** Windows
- **Runtime:** [.NET Framework 4.6.1](https://dotnet.microsoft.com/download/dotnet-framework) (or newer 4.x pre-installed on Windows 10/11)

## Building from Source

### Visual Studio

1. Open `TTTGame2.sln` in Visual Studio (2017 or newer with the **.NET desktop development** workload).
2. Set the configuration to **Release** and platform to **Any CPU**.
3. Build the solution (`Ctrl+Shift+B`). The executable is written to `TTTGame2\bin\Release\TTTGame2.exe`.

### Command Line (MSBuild)

```powershell
msbuild TTTGame2.sln /p:Configuration=Release /p:Platform="Any CPU"
```
