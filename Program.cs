using Raylib_cs;
namespace PongGame;

class Program
{
    public static void Main(string[] args)
    {
        Raylib.InitWindow(Booker.GetScreenWidth(), Booker.GetScreenHeight(), "Pong");
        Raylib.SetTargetFPS(Booker.GetScreenFPS());
        Raylib.SetExitKey(KeyboardKey.Null);
        Storage.Init();

        IGameState state = new MainMenuState(new Game());

        while (!Raylib.WindowShouldClose())
        {
            Audio.UpdateMusic();
            IGameState nextState = state.Update();
            if (nextState != state)
            {
                state = nextState;
            }
            state.Draw();
        }

        Storage.Unload();
        Raylib.CloseWindow();
    }
}