using Raylib_cs;
using System.Numerics;
namespace PongGame;
public class Ball
{
    public Vector2 Position;
    public Vector2 Velocity;
    public float Radius;

    public Ball(float x, float y, float radius, float speedX, float speedY)
    {
        Position = new Vector2(x, y);
        Velocity = new Vector2(speedX, speedY);
        Radius = radius;
    }

    public void Update(Paddle paddle1, Paddle paddle2)
    {
        Position.X += Velocity.X * Raylib.GetFrameTime();
        Position.Y += Velocity.Y * Raylib.GetFrameTime();

        if (Position.Y - Radius < 0 || Position.Y + Radius > Storage.Screen.Height)
        {
            Velocity.Y = -Velocity.Y;
			Audio.PlayPaddleHitSound();
        }

        if (Raylib.CheckCollisionCircleRec(Position, Radius, paddle1.Shape) ||
            Raylib.CheckCollisionCircleRec(Position, Radius, paddle2.Shape))
        {
            Velocity.X = -Velocity.X;
			Audio.PlayPaddleHitSound();
        }
    }
    
    public int CheckWinner()
    {
        if (Position.X < 0)
        {
            Position = new Vector2(Storage.Screen.Width / 2, Storage.Screen.Height / 2);
            Velocity = new Vector2(300, 150);
            return 2;
        }
        else if (Position.X > Storage.Screen.Width)
        {
            Position = new Vector2(Storage.Screen.Width / 2, Storage.Screen.Height / 2);
            Velocity = new Vector2(-300, 150);
            return 1;
        }
        return 0;
    }

    public void Draw()
    {
        Raylib.DrawCircleV(Position, Radius, Color.White);
    }
}