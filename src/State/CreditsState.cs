using Raylib_cs;
namespace PongGame;

public class CreditsState : IGameState
{
    private readonly Game game;

    public CreditsState(Game game)
    {
        this.game = game;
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
        Raylib.DrawText("CREDITS", Storage.Screen.Width / 2 - 70, 100, 40, Color.White);
        Raylib.DrawText("Game Design: Hacker95162", Storage.Screen.Width / 2 - 100, 250, 20, Color.White);
        Raylib.DrawText("Programming: Hacker95162", Storage.Screen.Width / 2 - 100, 280, 20, Color.White);
        Raylib.DrawText("Powered by Raylib-cs", Storage.Screen.Width / 2 - 100, 310, 20, Color.White);
        Raylib.DrawText("Press ESC to return to Main Menu", Storage.Screen.Width / 2 - 150, 450, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		return new GameLoadingState(game, NextState);
	}
}