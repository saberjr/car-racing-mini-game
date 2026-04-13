# Car Racing Mini Game

A top-down car dodging mini-game built with C# WinForms for a CS232 university project. Dodge oncoming traffic on a scrolling road for as long as possible. Your score climbs automatically — crash once and it's over.

---

## Gameplay

- The road scrolls continuously to simulate forward motion
- Enemy cars spawn from the top of the screen every 50 ticks in two alternating patterns
- Move your car up or down to dodge them
- Each collision is detected per-frame — any overlap ends the game
- Your score is shown in the window title bar and increments every 3 ticks

---

## Controls

| Key | Action |
|-----|--------|
| `↑` Arrow Up | Swerve up (moves car up by 150px) |
| `↓` Arrow Down | Swerve down (moves car down by 150px) |

Collision is checked immediately after every key press via `CrashCar()`, so reacting too late still registers a hit.

---

## Features

### Scrolling Road
- Road background is a single `CAdvActor` with a `Bitmap` and a `rcSrc` source rectangle
- Each tick, `rcSrc.X` advances by 1 (and by 40 on even ticks) to slide the viewport across the sprite sheet
- When `rcSrc.X` reaches the end of the bitmap, it wraps back to 0 — creating a seamless loop
- `DrawScene()` renders the road in two draw calls to cover the seam at the wrap point

### Enemy Spawning
Two spawn functions alternate every 50 ticks via `flagspawn`:
- `CreateActorCar2()` — spawns an enemy car at spawn pattern A
- `CreateActorCar3()` — spawns an enemy car at spawn pattern B

Each `CActorCar` stores position (`x`, `y`), velocity delta (`dx`, `dy`), crash flag, and a swerve counter.

### Car Movement
- `MoveCar2()` advances every enemy car downward each tick, simulating oncoming traffic
- Enemy cars that go off the bottom edge of the screen are removed from `LCar2`
- Player car (`LCar[0]`) only moves on key input — no auto-movement

### Collision Detection
Two collision checks run each tick and on every key press:
- `CrashCar2()` — per-frame AABB check between player car (`LCar[0]`) and all cars in `LCar2`; sets `flagcrash2 = 1` on hit
- `CrashCar()` — called immediately after each key press to catch collisions at the new position before the next tick

### Score System
- `KeepScore()` increments `score` every 3 ticks
- Score is written directly to `this.Text` (the window title bar) — no UI label needed

### Rendering Pipeline
`DrawDubb(Graphics g)` double-buffers every frame:
1. Draws to an off-screen `Bitmap off`
2. Calls `DrawScene()` — road background + all cars
3. Blits the completed buffer to the form in one `g.DrawImage()` call (prevents flicker)

---

## Architecture — OOP Class Design

| Class | Fields | Role |
|-------|--------|------|
| `CActorCar` | `x`, `y`, `dx`, `dy`, `flag`, `flagcrash`, `swervectr`, `swervectl`, `img` | Player car and enemy cars — position, velocity, state flags, sprite |
| `CAdvActor` | `rcDst`, `rcSrc`, `img` | Road background — uses source/dest rects for sprite-sheet scrolling |

Collections:
- `List<CActorCar> LCar` — player car (always 1 element)
- `List<CActorCar> LCar2` — all active enemy cars
- `List<CAdvActor> LActs` — road background (1 element)

---

## Project Structure

```
CarRacingMiniGame/
├── Form1.cs                # All game logic (~288 lines)
│   ├── CActorCar           # Car actor class — position, velocity, flags
│   ├── CAdvActor           # Background actor with viewport rect
│   ├── Form1 (partial)     # Game loop, input handler, render pipeline
│   ├── CreateActor()       # Init player car + road background
│   ├── CreateActorCar2/3() # Spawn enemy cars (alternating patterns)
│   ├── MoveCar2()          # Advance enemy cars each tick
│   ├── CrashCar/CrashCar2()# Collision detection — key press + per-tick
│   ├── KeepScore()         # Tick-based score incrementer
│   └── DrawDubb()          # Double-buffered render pipeline
├── Form1.Designer.cs       # WinForms auto-generated layout
├── Program.cs              # Entry point
├── App.config              # .NET runtime config
├── Properties/             # AssemblyInfo, Resources, Settings
├── CarRacingMiniGame.csproj
└── CarRacingMiniGame.sln
```

Road and car sprites are loaded from the build output directory (`bin/Debug/`) at startup.

---

## How to Run

1. Open `CarRacingMiniGame.sln` in **Visual Studio 2019 or later** (Windows only)
2. Confirm asset files (`.bmp`, `.png`, `.jpg`) are present in `bin/Debug/`
3. Build → Run (`F5`)

The game window launches maximized. Drive with `↑` / `↓` to dodge incoming cars.

> **Platform note:** WinForms and GDI+ are Windows-only. Targets .NET Framework 4.7.2.

---

## Course Context

Built for **CS232 — Object-Oriented Programming** at MSA University (Semester 4) as a mini-game project. Demonstrates: OOP class design for game entities, timer-driven game loops at 100ms intervals, sprite-sheet scrolling via `rcSrc` clipping, AABB collision detection, real-time keyboard input, and double-buffered GDI+ rendering.
