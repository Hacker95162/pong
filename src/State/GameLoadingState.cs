using Raylib_cs;
namespace PongGame;
public class GameLoadingState : IGameState
{
    private readonly Game game;
    private float loadingTimer;
    private const float loadingDuration = 0.5f;
	private IGameState NextState;

    public GameLoadingState(Game game, IGameState NextState)
    {
		this.game = game;
        this.NextState = NextState;
        loadingTimer = 0;
    }

    public IGameState Update()
    {
        loadingTimer += Raylib.GetFrameTime();
        if (loadingTimer >= loadingDuration)
        {
            return ChangeState(this.NextState);
        }
        return this;
    }

    public void Draw()
    {
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawText("LOADING...", Storage.Screen.Width / 2 - 70, Storage.Screen.Height / 2, 40, Color.White);
        Raylib.EndDrawing();
    }
	
	public IGameState ChangeState(IGameState NextState){
		return NextState;
	}
}