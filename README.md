# Car Racing Mini Game

A top-down car dodging mini-game built with C# WinForms for a university CS232 course. Dodge oncoming traffic on a scrolling road for as long as possible — your score climbs every second you survive.

## Gameplay

- Control your car with Up/Down arrow keys to switch lanes
- Oncoming enemy cars spawn periodically and move toward you
- Crash into an enemy car = game over
- Score increments automatically — survive longer for a higher score

## Controls

| Key | Action |
|-----|--------|
| Arrow Up | Swerve up (move car up the screen) |
| Arrow Down | Swerve down (move car down the screen) |

## Features

- **Scrolling road** — animated road background using sprite sheet clipping (`rcSrc` offset scroll)
- **Enemy spawning** — two alternating spawn patterns (`CreateActorCar2` / `CreateActorCar3`) on a 50-tick interval
- **Crash detection** — per-frame collision check between player car and all enemy cars
- **Score system** — increments every 3 ticks, displayed in window title bar
- **Double buffering** — off-screen `Bitmap` (`DrawDubb`) for flicker-free rendering
- **Swerve counter** — tracks consecutive swerves left/right for movement logic

## Tech Stack

| | |
|---|---|
| Language | C# |
| Framework | .NET Framework 4.7.2 |
| UI | Windows Forms (WinForms) |
| Rendering | GDI+ (`System.Drawing`) |
| Game loop | `Timer` at 100ms tick |

## Project Structure

```
CarRacingMiniGame/
├── Form1.cs              # All game logic — spawning, movement, collision, score
├── Form1.Designer.cs     # WinForms designer-generated layout
├── Program.cs            # Entry point
├── Properties/           # Assembly info, resources
├── CarRacingMiniGame.csproj
└── CarRacingMiniGame.sln
```

Assets (road background BMP, car sprites) are loaded from the build output directory at runtime.

## How to Run

1. Open `CarRacingMiniGame.sln` in **Visual Studio** (Windows)
2. Ensure asset files (`.bmp`, `.png`, `.jpg`) are present in `bin/Debug/`
3. Build → Run (`F5`)

> Requires Windows — WinForms is not cross-platform.

## Course Context

Built for **CS232 — Object-Oriented Programming** as a mini-game project demonstrating OOP class design (`CActorCar`, `CAdvActor`), game loop architecture, sprite rendering with GDI+, and real-time input handling.
