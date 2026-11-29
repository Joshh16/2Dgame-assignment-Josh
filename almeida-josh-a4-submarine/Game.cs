
using System;
using System.Numerics;


namespace MohawkGame2D
{
    
    public class Game
    {
        private Submarine submarine = new Submarine();

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Submarine Search");
        }
        
        public void Update()
        {
            Window.ClearBackground(5, 45, 75);
            
            submarine.MoveSubmarine();

            submarine.DrawSubmarine();
        }
    }

}
