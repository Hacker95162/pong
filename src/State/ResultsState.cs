using Raylib_cs;
namespace PongGame;
public class ResultsState : IGameState
{
    private readonly Game game;

    public ResultsState(Game game)
    {
        this.game = game;
    }

    public IGameState Update()
    {
        if (Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            return ChangeState(new GameplayState(new Game()));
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
        string winnerText = game.WinningPlayer == 1 ? "Player 1 Wins!" : "Player 2 Wins!";
        Raylib.DrawText(winnerText, Storage.Screen.Width / 2 - 100, 200, 40, Color.White);
        Raylib.DrawText($"Final Score: {game.Score1} - {game.Score2}", Storage.Screen.Width / 2 - 100, 300, 20, Color.White);
        Raylib.DrawText("Press ENTER to Restart", Storage.Screen.Width / 2 - 120, 400, 20, Color.White);
        Raylib.DrawText("Press ESC for Main Menu", Storage.Screen.Width / 2 - 120, 450, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		return new GameLoadingState(game, NextState);
	}
}