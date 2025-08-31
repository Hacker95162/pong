using Raylib_cs;
namespace PongGame;
public class Paddle
{
    public Rectangle Shape;
    public float Speed;
    
    public Paddle(float x, float y, float width, float height, float speed)
    {
        Shape = new Rectangle(x, y, width, height);
        Speed = speed;
    }
    
    public void Update(KeyboardKey inputUp, KeyboardKey inputDown)
    {
        if (Raylib.IsKeyDown(inputUp))
            Shape.Y -= Speed * Raylib.GetFrameTime();
        if (Raylib.IsKeyDown(inputDown))
            Shape.Y += Speed * Raylib.GetFrameTime();

        if (Shape.Y < 0) Shape.Y = 0;
        if (Shape.Y + Shape.Height > Storage.Screen.Height) 
            Shape.Y = Storage.Screen.Height - Shape.Height;
    }
    
    public void Draw()
    {
        Raylib.DrawRectangleRec(Shape, Color.White);
    }
}