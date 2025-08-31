using Raylib_cs;
namespace PongGame;

public class OptionsState : IGameState
{
    private readonly Game game;
    private float musicVolume;
    private float soundVolume;

    public OptionsState(Game game)
    {
        this.game = game;
        musicVolume = Booker.GetMusicVolume();
        soundVolume = Booker.GetSoundVolume();
        Audio.PlayBackgroundMusic();
    }

    public IGameState Update()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Up))
        {
            musicVolume = Math.Clamp(musicVolume + 0.1f, 0.0f, 1.0f);
            Storage.MusicVolume = musicVolume;
            Audio.UpdateVolumes();
            Audio.PlayMenuSelectSound();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Down))
        {
            musicVolume = Math.Clamp(musicVolume - 0.1f, 0.0f, 1.0f);
            Storage.MusicVolume = musicVolume;
            Audio.UpdateVolumes();
            Audio.PlayMenuSelectSound();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Right))
        {
            soundVolume = Math.Clamp(soundVolume + 0.1f, 0.0f, 1.0f);
            Storage.SoundVolume = soundVolume;
            Audio.UpdateVolumes();
            Audio.PlayMenuSelectSound();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Left))
        {
            soundVolume = Math.Clamp(soundVolume - 0.1f, 0.0f, 1.0f);
            Storage.SoundVolume = soundVolume;
            Audio.UpdateVolumes();
            Audio.PlayMenuSelectSound();
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            Storage.SaveSettings();
			Storage.Reload();
            Audio.PlayMenuSelectSound();
            return ChangeState(new MainMenuState(game));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Escape))
        {
            return ChangeState(new MainMenuState(game));
        }
        return this;
    }

    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawText("OPTIONS", Booker.GetScreenWidth() / 2 - 70, 100, 40, Color.White);
        Raylib.DrawText($"Music Volume: {musicVolume:F1} (Up/Down to adjust)", Booker.GetScreenWidth() / 2 - 150, 250, 20, Color.White);
        Raylib.DrawText($"Sound Volume: {soundVolume:F1} (Left/Right to adjust)", Booker.GetScreenWidth() / 2 - 150, 280, 20, Color.White);
        Raylib.DrawText("Press ENTER to save and return", Booker.GetScreenWidth() / 2 - 150, 350, 20, Color.White);
        Raylib.DrawText("Press ESC to cancel", Booker.GetScreenWidth() / 2 - 150, 380, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	
	public IGameState ChangeState(IGameState NextState){
		return new GameLoadingState(game, NextState);
	}
}