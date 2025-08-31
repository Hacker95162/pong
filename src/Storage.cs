using Raylib_cs;
using System;
using System.Collections.Generic;
using System.IO;

namespace PongGame;

public static class Storage
{
    public static readonly (int Width, int Height, int FPS) Screen = (800, 600, 60);
    public static Music BackgroundMusic { get; private set; }
    public static List<Sound> PaddleHitSounds { get; private set; }
    public static Sound ScoreSound { get; private set; }
    public static Sound MenuSelectSound { get; private set; }
    public static float MusicVolume { get; set; }
    public static float SoundVolume { get; set; }

    public static void Init()
    {
        Raylib.InitAudioDevice();
        string assetsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sound");
        try
        {	
			// Sound init
            BackgroundMusic = Raylib.LoadMusicStream(Path.Combine(assetsPath, "background_music.mp3"));
            PaddleHitSounds = new List<Sound> { Raylib.LoadSound(Path.Combine(assetsPath, "hit.wav")) };
            ScoreSound = Raylib.LoadSound(Path.Combine(assetsPath, "score.wav"));
            MenuSelectSound = Raylib.LoadSound(Path.Combine(assetsPath, "menu_select.wav"));
			
            LoadSettings(); // Setting file init
			LoadMusicSettings();
			// the same Reload()
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading audio: {ex.Message}");
        }
    }

    public static void SaveSettings()
    {
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.txt");
        try
        {
            File.WriteAllLines(filePath, new[]
            {
                $"MusicVolume={MusicVolume}",
                $"SoundVolume={SoundVolume}"
            });
            Console.WriteLine($"Saved settings to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving settings: {ex.Message}");
        }
    }

    private static void LoadSettings()
    {
        string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.txt");
        try
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (string line in lines)
                {
                    var parts = line.Split('=');
                    if (parts.Length == 2)
                    {
                        if (parts[0] == "MusicVolume" && float.TryParse(parts[1], out float musicVol))
                            MusicVolume = Math.Clamp(musicVol, 0.0f, 1.0f);
                        else if (parts[0] == "SoundVolume" && float.TryParse(parts[1], out float soundVol))
                            SoundVolume = Math.Clamp(soundVol, 0.0f, 1.0f);
                    }
                }
            }
            else
            {
                MusicVolume = 0.5f;
                SoundVolume = 0.8f;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading settings: {ex.Message}");
            MusicVolume = 0.5f;
            SoundVolume = 0.8f;
        }
    }
	public static void LoadMusicSettings(){
		Raylib.SetMusicVolume(BackgroundMusic, MusicVolume);
		foreach (Sound sound in PaddleHitSounds)
			Raylib.SetSoundVolume(sound, SoundVolume);
		Raylib.SetSoundVolume(ScoreSound, SoundVolume);
		Raylib.SetSoundVolume(MenuSelectSound, SoundVolume);
	}
	
	public static void Reload(){
		LoadSettings();
		LoadMusicSettings();
	}

    public static void Unload()
    {
        if (Raylib.IsMusicValid(BackgroundMusic))
        {
            Raylib.StopMusicStream(BackgroundMusic);
            Raylib.UnloadMusicStream(BackgroundMusic);
        }
        foreach (var sound in PaddleHitSounds)
        {
            if (Raylib.IsSoundValid(sound))
                Raylib.UnloadSound(sound);
        }
        if (Raylib.IsSoundValid(ScoreSound))
            Raylib.UnloadSound(ScoreSound);
        if (Raylib.IsSoundValid(MenuSelectSound))
            Raylib.UnloadSound(MenuSelectSound);
        Raylib.CloseAudioDevice();
    }
}