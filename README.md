<p align="center">
  <img src="Assets/app.png" alt="TTTGame2 Icon" width="128" height="128" />
</p>

<h1 align="center">TTTGame2</h1>

<p align="center">
  A lightweight Windows Tic-Tac-Toe desktop game (WinForms, .NET Framework 4.8) featuring both a clickable graphical board and reusable pattern-based game logic.
</p>

## Features

- **Configurable Board Size & Win Length** — Choose any grid size from **3×3** (default) up to **10×10** with independent **Width**, **Height**, and **In a row** (`3` up to `max(Width, Height)`) controls right in the top bar.
- **Pattern-Based Win Checking** — Detects *N*-in-a-row horizontal, vertical, and diagonal winning combinations on any board size (including last-move wins) and highlights the winning cells in red.
- **Dynamic Desktop GUI** — Windows Forms interface that automatically resizes the grid, cells, font size, and window to fit the selected board dimensions, with full English UI text.
- **Reusable Game Core** — Includes both GUI (`GuiTTTGame`) and console/ASCII (`AsciiTTTGame`) front-end classes sharing the same cached `TTTGame` and `Pattern` logic.
- **Instant Reset** — Start a fresh round cleanly at any time with full board and state reset.

## Requirements

- **OS:** Windows
- **Runtime:** [.NET Framework 4.8](https://dotnet.microsoft.com/download/dotnet-framework/net48) (pre-installed on modern Windows 10/11)

## Download & Run

1. Go to the [Releases](https://github.com/BenSabah/TTTGame2/releases) page and download `TTTGame2.exe`.
2. Run `TTTGame2.exe` directly — no installation required.

## Building from Source

### Visual Studio

1. Open `TTTGame2.sln` in Visual Studio (2017 or newer with the **.NET desktop development** workload).
2. Set the configuration to **Release** and platform to **Any CPU**.
3. Build the solution (`Ctrl+Shift+B`). The executable is written to `TTTGame2\bin\Release\TTTGame2.exe`.

### Command Line (MSBuild)

```powershell
msbuild TTTGame2.sln /p:Configuration=Release /p:Platform="Any CPU"
```

## Releases (CI/CD)

This repository uses GitHub Actions ([`.github/workflows/release.yml`](.github/workflows/release.yml)):

- Triggering **workflow_dispatch** builds `TTTGame2.exe` in **Release** mode and uploads it as a workflow artifact.
- Pushing an annotated version tag matching `v*` (for example `v1.0.0`) builds `TTTGame2.exe` and publishes a GitHub Release with generated release notes:

```powershell
git tag -a v1.0.0 -m "v1.0.0: Initial release"
git push github v1.0.0
```
