using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Submarine
    {
        // Submarine position and movement speed
        public Vector2 Position;
        public float Speed;

        // Set the starting position and speed
        public Submarine()
        {
            Position = new Vector2(400, 300);
            Speed = 200;
        }
        // Draw the submarine
        public void DrawSubmarine()
        {
            // Yellow submarine body
            Draw.FillColor = new Color(245, 190, 50);
            Draw.LineColor = Color.Black;
            Draw.LineSize = 3;
            Draw.Ellipse(Position, new Vector2(100, 40));

            // Draw submarine front light
            Draw.FillColor = new Color(255, 255, 150);
            Draw.LineColor = Color.Black;
            Draw.LineSize = 1;
            Draw.Circle(Position + new Vector2(42, 0), 5);

            // Submarine window
            Draw.FillColor = new Color(90, 200, 230);
            Draw.Circle(Position + new Vector2(15, 0), 10);
        }

        // Move submarine using WASD
        public void MoveSubmarine()
        {
            Vector2 direction = Input.GetAxis2(
                KeyboardKey.A, //Left
                KeyboardKey.D, //Right
                KeyboardKey.W, //Up
                KeyboardKey.S //Down
            );

            Position += direction * Speed * Time.DeltaTime;
            
            // Keep submarine within the window boundaries
            if (Position.X < 50)
            {
                Position.X = 50;
            }

            if (Position.X > 750)
            {
                Position.X = 750;
            }

            if (Position.Y < 20)
            {
                Position.Y = 20;
            }

            if (Position.Y > 580)
            {
                Position.Y = 580;
            }
        }
     }
  }