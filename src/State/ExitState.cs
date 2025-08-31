using Raylib_cs;
namespace PongGame;

public class ExitState : IGameState
{
    private readonly Game game;
    private float countdownTimer;
    private const float countdownDuration = 5.0f;
    public ExitState(Game game)
    {
        this.game = game;
        countdownTimer = countdownDuration;
        Audio.StopBackgroundMusic();
    }

    public IGameState Update()
    {
        countdownTimer -= Raylib.GetFrameTime();
        if (countdownTimer <= 0)
        {
			/*
			WARNING: GLFW: Error: 65537 Description: The GLFW library is not initialized
			Fatal error. System.AccessViolationException: Attempted to read or write protected memory. This is often an indication that other memory is corrupt.
			Repeat 2 times:
			--------------------------------
			   at Raylib_cs.Raylib.DrawText(SByte*, Int32, Int32, Int32, Raylib_cs.Color)
			--------------------------------
			   at Raylib_cs.Raylib.DrawText(System.String, Int32, Int32, Int32, Raylib_cs.Color)
			   at PongGame.ExitState.Draw()
			   at PongGame.Program.Main(System.String[])
			*/
						// Bad example - should be fix later
            Raylib.CloseWindow();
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
        Raylib.DrawText("On hold! Initiate self-destruct", Storage.Screen.Width / 2 - 150, 200, 20, Color.White);
        Raylib.DrawText($"Exiting in {countdownTimer:F1} seconds...", Storage.Screen.Width / 2 - 100, 300, 20, Color.White);
        Raylib.DrawText("Press ESC to terminate order", Storage.Screen.Width / 2 - 100, 350, 20, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		return new GameLoadingState(this.game, NextState);
	}
}