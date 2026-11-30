
using System;
using System.Numerics;


namespace MohawkGame2D
{
    
    public class Game
    {
        private Submarine submarine = new Submarine();
        private Sample[] samples = new Sample[5];
        private Jellyfish[] jellyfish = new Jellyfish[4];

        // Player lives and collision tracking
        private int lives = 3;
        private bool submarineTouchingJellyfish = false;

        // Sample counter
        private int samplesCollected = 0;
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

            // Four jellyfish enemies
            jellyfish[0] = new Jellyfish(new Vector2(100, 200), true);
            jellyfish[1] = new Jellyfish(new Vector2(700, 275), false);
            jellyfish[2] = new Jellyfish(new Vector2(200, 350), true);
            jellyfish[3] = new Jellyfish(new Vector2(600, 500), false);
        }
        
        public void Update()
        {
            Window.ClearBackground(5, 45, 75);
            
            submarine.MoveSubmarine();

            // Check for hitboxes and draw samples
            for (int i = 0; i < samples.Length; i++)
            {
                if (!samples[i].IsCollected())
                {
                    float distance = Vector2.Distance(
                        submarine.Position,
                        samples[i].GetPosition()
                    );

                    // Collect sample when submarine touches it
                    if (distance < 45)
                    {
                        samples[i].Collect();
                        samplesCollected++;
                    }
                }

                samples[i].DrawSample();
            }
            
            // Check for jellyfish collisions
            bool touchingJellyfish = false;

            // Move and draw all four jellyfish
            for (int i = 0; i < jellyfish.Length; i++)
            {
                jellyfish[i].MoveJellyfish();
                jellyfish[i].DrawJellyfish();
                float distance = Vector2.Distance(
                submarine.Position,
                jellyfish[i].GetPosition()
            );
                // Check submarine hitbox for jellyfish collisions
                if (distance < 55)
                {
                    touchingJellyfish = true;
                }
            }
            
            // Remove one life when a new collision occurs
            if (touchingJellyfish && !submarineTouchingJellyfish && lives > 0)
            {
                lives--;

                Console.WriteLine("Lives remaining: " + lives);
            }

            // Remember whether the submarine is touching an enemy
            submarineTouchingJellyfish = touchingJellyfish;
            
            
            submarine.DrawSubmarine();

            // Draw lives and sample counters
            Text.Draw("Lives:" + lives, new Vector2(20, 20));
            Text.Draw("Samples:" + samplesCollected + "/5", new Vector2(590, 560));
        }
    }
 }
