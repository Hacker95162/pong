using Raylib_cs;
namespace PongGame;
public class MainMenuState : IGameState
{
    private readonly Game game;

    public MainMenuState(Game game)
    {
		Audio.PlayBackgroundMusic();
        this.game = game;
    }

    public IGameState Update()
    {
        IGameState NextState = InputEvent();
        return NextState;
    }

    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawText("PONG", Storage.Screen.Width / 2 - 50, 100, 40, Color.White);
        Raylib.DrawText("Press ENTER to Start", Storage.Screen.Width / 2 - 100, 250, 20, Color.White);
        Raylib.DrawText("Press O for Options", Storage.Screen.Width / 2 - 100, 280, 20, Color.White);
        Raylib.DrawText("Press S for Scoreboard", Storage.Screen.Width / 2 - 100, 310, 20, Color.White);
        Raylib.DrawText("Press C for Credits", Storage.Screen.Width / 2 - 100, 340, 20, Color.White);
        Raylib.DrawText("Press ESC to Exit", Storage.Screen.Width / 2 - 100, 370, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		Audio.PlayMenuSelectSound();
		return new GameLoadingState(this.game, NextState);
	}
	
	private IGameState InputEvent(){
		if (Raylib.IsKeyPressed(KeyboardKey.Enter))
        {
            return ChangeState(new GameplayState(game));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.O))
        {
            return ChangeState(new OptionsState(game));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.S))
        {
            return ChangeState(new ScoreboardState(game));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.C))
        {
            return ChangeState(new CreditsState(game));
        }
        else if (Raylib.IsKeyPressed(KeyboardKey.Escape))
        {
            return ChangeState(new ExitState(game));
        }
        return this;
	}
}