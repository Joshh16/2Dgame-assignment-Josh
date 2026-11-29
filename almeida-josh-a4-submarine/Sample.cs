using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Sample
    {
        // Sample position and collection status
        private Vector2 position;
        private bool isCollected;

        // Set the sample's starting position
        public Sample(Vector2 startPosition)
        {
            position = startPosition;
            isCollected = false;
        }

        // Get sample's position
        public Vector2 GetPosition()
        {
            return position;
        }

        // Check if sample has been collected
        public bool IsCollected()
        {
            return isCollected;
        }

        // Mark sample as collected
        public void Collect()
        {
            isCollected = true;
        }
        
        // Draw sample on screen
        public void DrawSample()
        {
            if (isCollected)
            {
                return;
            }

            Draw.FillColor = new Color(255, 210, 60);
            Draw.LineColor = Color.Black;
            Draw.LineSize = 2;
            Draw.Circle(position, 12);
        }
    }
}