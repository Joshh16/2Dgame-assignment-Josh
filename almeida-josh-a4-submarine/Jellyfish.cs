
using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Jellyfish
    {
        // Jellyfish position, direction, and speed
        private Vector2 position;
        private Vector2 direction;
        private float speed;

        // Set the starting position and direction
        public Jellyfish(Vector2 startPosition, bool movingRight)
        {
            position = startPosition;
            speed = 200;

            if (movingRight)
            {
                direction = new Vector2(1, 0);
            }
            else
            {
                direction = new Vector2(-1, 0);
            }
        }

        // Get the jellyfish position
        public Vector2 GetPosition()
        {
            return position;
        }

        // Move the jellyfish horizontally
        public void MoveJellyfish()
        {
            position += direction * speed * Time.DeltaTime;

            // Reverse direction at screen boundaries
            if (position.X < 25)
            {
                position.X = 25;
                direction.X = 1;
            }

            if (position.X > 775)
            {
                position.X = 775;
                direction.X = -1;
            }
        }

        // Draw the jellyfish
        public void DrawJellyfish()
        {
            // Draw tentacles
            Draw.FillColor = new Color(150, 80, 200);
            Draw.Ellipse(position + new Vector2(-12, 16), new Vector2(6, 18));
            Draw.Ellipse(position + new Vector2(0, 18), new Vector2(6, 18));
            Draw.Ellipse(position + new Vector2(12, 16), new Vector2(6, 18));

            // Draw jellyfish body
            Draw.FillColor = new Color(190, 110, 230);
            Draw.LineColor = Color.Black;
            Draw.LineSize = 2;
            Draw.Ellipse(position, new Vector2(40, 30));

            // Draw eyes
            Draw.FillColor = Color.Black;
            Draw.Circle(position + new Vector2(-8, -2), 3);
            Draw.Circle(position + new Vector2(8, -2), 3);
        }
    }
}
