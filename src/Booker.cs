using Raylib_cs;
using System;

namespace PongGame;

public static class Booker
{
    public static Music GetBackgroundMusic() => Storage.BackgroundMusic;

    public static Sound GetPaddleHitSound() => Storage.PaddleHitSounds[0]; // Returns first sound for now

    public static Sound GetRandomPaddleHitSound()
    {
        if (Storage.PaddleHitSounds.Count == 0)
            return default;
        Random random = new Random();
        return Storage.PaddleHitSounds[random.Next(Storage.PaddleHitSounds.Count)];
    }

    public static Sound GetScoreSound() => Storage.ScoreSound;

    public static Sound GetMenuSelectSound() => Storage.MenuSelectSound;

    public static float GetMusicVolume() => Storage.MusicVolume;

    public static float GetSoundVolume() => Storage.SoundVolume;

    public static int GetScreenWidth() => Storage.Screen.Width;

    public static int GetScreenHeight() => Storage.Screen.Height;

    public static int GetScreenFPS() => Storage.Screen.FPS;
	
	// Used for Get funtion customer, rather simple get // used for future extend
}