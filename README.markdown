# Pong Game

A classic Pong game built with C# (.NET 8.0) and Raylib-cs 7.0.1. Features include two-player gameplay, audio (background music and sound effects), adjustable volume settings, score saving, and an exit countdown.

## Features

- **Gameplay**: Two players (W/S for Player 1, Up/Down for Player 2), pause with Space, exit to menu with Esc.
- **Audio**: Background music and sound effects (paddle hits, scoring, menu navigation).
- **Options**: Adjust music and sound volumes (saved to `settings.txt`).
- **Scoreboard**: Scores saved to `scores.txt`.
- **Exit State**: Countdown timer before quitting (cancel with Esc).
- **Extensibility**: Supports multiple paddle hit sounds (via `Booker.GetRandomPaddleHitSound`).

## Prerequisites

- **.NET 8.0 SDK**: Required to build and run the source code. Download from dotnet.microsoft.com.
- **Operating System**: Windows (tested), Linux/macOS (build with appropriate RID).
- **Hardware**: OpenGL-compatible GPU for Raylib-cs.

## Setup and Build

1. **Clone the Repository**:

   ```bash
   git clone https://github.com/Hacker95162/pong
   cd pong
   ```

2. **Build the Project**:

   ```bash
   dotnet build -c Release
   ```

3. **Run the Game**:

   ```bash
   dotnet run -c Release
   ```

4. **Create a Standalone Executable** (Windows):

   ```bash
   dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:PublishTrimmed=true -p:PublishReadyToRun=true
   ```

   - Output: `bin/Release/net8.0/win-x64/publish/pong.exe`
   - Run `pong.exe` directly (no .NET required).

## Project Structure

```
pong/
├── sound/                    # Audio files
│   ├── background_music.mp3
│   ├── paddle_hit.wav
│   ├── score.wav
│   ├── menu_select.wav
├── src/                      # C# source code
│   ├── IGameState.cs
│   ├── MainMenuState.cs
│   ├── OptionsState.cs
│   ├── GameLoadingState.cs
│   ├── GameplayState.cs
│   ├── ResultsState.cs
│   ├── ScoreboardState.cs
│   ├── CreditsState.cs
│   ├── ExitState.cs
│   ├── Paddle.cs
│   ├── Ball.cs
│   ├── Game.cs
│   ├── Storage.cs
│   ├── Audio.cs
│   ├── Booker.cs
├── Program.cs                # Entry point
├── pong.csproj               # Project file
├── settings.txt              # Volume settings
├── scores.txt                # Generated score file
├── .gitignore                # Excludes build artifacts
├── README.md                 # This file
```

## Controls

- **Player 1**: W (up), S (down)
- **Player 2**: Up Arrow, Down Arrow
- **Pause**: Space
- **Menu Navigation**: Enter (select), Esc (back), O (Options), S (Scoreboard), C (Credits), ESC (Exit)
- **Options**: Up/Down (music volume), Left/Right (sound volume), Enter (save), Esc (cancel)

## Notes for HR

- The game uses a static `Storage` class for settings and audio, `Booker` for accessing resources, and `Audio` for playback.
- Designed for extensibility (e.g., supports multiple paddle hit sounds via `Booker.GetRandomPaddleHitSound`).
- No console window in the published executable (`WinExe` output type).
- All dependencies are bundled in the standalone executable.

## Troubleshooting

- **No Audio**: Ensure `assets` folder is in the same directory as `pong.exe` or build output.
- **Build Errors**: Verify .NET 8.0 SDK is installed and run `dotnet restore`.
- **Graphics Issues**: Update GPU drivers for OpenGL support.
- **Logs**: Check `log.txt` (if enabled) for errors (e.g., missing audio files).
