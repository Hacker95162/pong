using Raylib_cs;
namespace PongGame;
public class GameplayState : IGameState
{
    private readonly Game game;
    private const int winningScore = 5;
	private bool pause;

    public GameplayState(Game game)
    {
        this.game = game;
		this.pause = true;
		Audio.PlayBackgroundMusic();
    }

    public IGameState Update()
    {
		if(Raylib.IsKeyPressed(KeyboardKey.Space)) this.pause = !this.pause;
		if(this.pause) return this;
		
        game.Player1.Update(KeyboardKey.W, KeyboardKey.S);
        game.Player2.Update(KeyboardKey.Up, KeyboardKey.Down);
        game.Ball.Update(game.Player1, game.Player2);

        switch (game.Ball.CheckWinner())
        {
            case 1:
                game.Score1++;
				pause = true;
                if (game.Score1 >= winningScore)
                {
                    game.GameWon = true;
                    game.WinningPlayer = 1;
					game.SaveScore();
                    return new ResultsState(game);
                }
                break;
            case 2:
                game.Score2++;
				pause = true;
                if (game.Score2 >= winningScore)
                {
                    game.GameWon = true;
                    game.WinningPlayer = 2;
					game.SaveScore();
                    return new ResultsState(game);
                }
                break;
        }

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
        game.Player1.Draw();
        game.Player2.Draw();
        game.Ball.Draw();
        Raylib.DrawText($"Player 1: {game.Score1}", 50, 20, 20, Color.White);
        Raylib.DrawText($"Player 2: {game.Score2}", Storage.Screen.Width - 150, 20, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		return new GameLoadingState(game, NextState);
	}
}