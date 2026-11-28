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
    }
}