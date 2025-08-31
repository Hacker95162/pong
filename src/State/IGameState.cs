namespace PongGame;
public interface IGameState
{
    IGameState Update();
    void Draw();
	IGameState ChangeState(IGameState NextState);
	
}