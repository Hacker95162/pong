namespace PongGame;
public class Game
{
    public Paddle Player1 { get; set; }
    public Paddle Player2 { get; set; }
    public Ball Ball { get; set; }
    public int Score1 { get; set; }
    public int Score2 { get; set; }
    public bool GameWon { get; set; }
    public int WinningPlayer { get; set; }

    public Game()
    {
        Player1 = new Paddle(50, 250, 20, 100, 400);
        Player2 = new Paddle(Storage.Screen.Width - 70, 250, 20, 100, 400);
        Ball = new Ball(Storage.Screen.Width / 2, Storage.Screen.Height / 2, 10, 300, 150);
        Score1 = 0;
        Score2 = 0;
        GameWon = false;
        WinningPlayer = 0;
    }
	
	public void SaveScore()
    {
        string filePath = "scores.txt";
        string playerName = WinningPlayer == 1 ? "Player1" : "Player2";
        int score = WinningPlayer == 1 ? Score1 : Score2;
        try
        {
            File.AppendAllText(filePath, $"{playerName},{score}\n");
            Console.WriteLine($"Saved score: {playerName},{score} to {filePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving score: {ex.Message}");
        }
    }
}