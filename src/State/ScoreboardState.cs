using Raylib_cs;
using System;
using System.Collections.Generic;
using System.IO;
namespace PongGame;

public class ScoreboardState : IGameState
{
    private readonly Game game;
    private List<(string Player, int Score)> highScores;

    public ScoreboardState(Game game)
    {
        this.game = game;
        LoadHighScores();
    }

    private void LoadHighScores()
    {
        highScores = new List<(string Player, int Score)>();
        string filePath = "scores.txt";
        try
        {
            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);
                foreach (var line in lines)
                {
                    var parts = line.Split(',');
                    if (parts.Length == 2 && int.TryParse(parts[1], out int score))
                    {
                        highScores.Add((parts[0], score));
                    }
                }
                highScores.Sort((a, b) => b.Score.CompareTo(a.Score));
                if (highScores.Count > 5) highScores = highScores.GetRange(0, 5);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading scores: {ex.Message}");
        }
    }

    public IGameState Update()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Escape))
        {
            return ChangeState(new MainMenuState(game));
        }
        return this;
    }

    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawText("SCOREBOARD", Storage.Screen.Width / 2 - 100, 100, 40, Color.White);
        
        if (highScores.Count == 0)
        {
            Raylib.DrawText("No scores yet!", Storage.Screen.Width / 2 - 80, 300, 20, Color.White);
        }
        else
        {
            for (int i = 0; i < highScores.Count; i++)
            {
                string scoreText = $"{i + 1}. {highScores[i].Player}: {highScores[i].Score}";
                Raylib.DrawText(scoreText, Storage.Screen.Width / 2 - 80, 250 + i * 30, 20, Color.White);
            }
        }
        
        Raylib.DrawText("Press ESC to return to Main Menu", Storage.Screen.Width / 2 - 150, 450, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		return new GameLoadingState(game, NextState);
	}
}