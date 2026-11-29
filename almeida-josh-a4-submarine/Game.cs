
using System;
using System.Numerics;


namespace MohawkGame2D
{
    
    public class Game
    {
        private Submarine submarine = new Submarine();
        private Sample[] samples = new Sample[5];
        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Submarine Search");
            
            // Five samples
            samples[0] = new Sample(new Vector2(150, 120));
            samples[1] = new Sample(new Vector2(650, 120));
            samples[2] = new Sample(new Vector2(150, 450));
            samples[3] = new Sample(new Vector2(650, 450));
            samples[4] = new Sample(new Vector2(400, 150));
        }
        
        public void Update()
        {
            Window.ClearBackground(5, 45, 75);
            
            submarine.MoveSubmarine();

            // Draw all five samples
            for (int i = 0; i < samples.Length; i++)
            {
                samples[i].DrawSample();
            }

            submarine.DrawSubmarine();
        }
    }

}
