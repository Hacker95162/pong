using Raylib_cs;
using System;

namespace PongGame;

public static class Audio
{
    private static bool isMusicPlaying;

    static Audio()
    {
        isMusicPlaying = false;
    }

    public static void PlayBackgroundMusic()
    {
        Music music = Booker.GetBackgroundMusic();
        if (!isMusicPlaying && Raylib.IsMusicValid(music))
        {
            Raylib.PlayMusicStream(music);
            isMusicPlaying = true;
        }
    }

    public static void UpdateMusic()
    {
        Music music = Booker.GetBackgroundMusic();
        if (isMusicPlaying && Raylib.IsMusicValid(music))
        {
            Raylib.UpdateMusicStream(music);
        }
    }

    public static void StopBackgroundMusic()
    {
        Music music = Booker.GetBackgroundMusic();
        if (isMusicPlaying && Raylib.IsMusicValid(music))
        {
            Raylib.StopMusicStream(music);
            isMusicPlaying = false;
        }
    }

    public static void PlayPaddleHitSound()
    {
        Sound sound = Booker.GetPaddleHitSound();
        if (Raylib.IsSoundValid(sound))
            Raylib.PlaySound(sound);
    }

    public static void PlayScoreSound()
    {
        Sound sound = Booker.GetScoreSound();
        if (Raylib.IsSoundValid(sound))
            Raylib.PlaySound(sound);
    }

    public static void PlayMenuSelectSound()
    {
        Sound sound = Booker.GetMenuSelectSound();
        if (Raylib.IsSoundValid(sound))
            Raylib.PlaySound(sound);
    }

    public static void UpdateVolumes()
    {
        Music music = Booker.GetBackgroundMusic();
        if (Raylib.IsMusicValid(music))
            Raylib.SetMusicVolume(music, Booker.GetMusicVolume());
        foreach (var sound in Storage.PaddleHitSounds)
        {
            if (Raylib.IsSoundValid(sound))
                Raylib.SetSoundVolume(sound, Booker.GetSoundVolume());
        }
        Sound ScoreSound = Booker.GetScoreSound();
        if (Raylib.IsSoundValid(ScoreSound))
            Raylib.SetSoundVolume(ScoreSound, Booker.GetSoundVolume());
        Sound MenuSound = Booker.GetMenuSelectSound();
        if (Raylib.IsSoundValid(MenuSound))
            Raylib.SetSoundVolume(MenuSound, Booker.GetSoundVolume());
    }
}