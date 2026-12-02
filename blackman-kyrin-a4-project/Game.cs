using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Game
    {
        private const int TotalWaves = 2;
        private readonly Vector2[] path =
        {
            new Vector2(28, 170), new Vector2(280, 170),
            new Vector2(280, 440), new Vector2(540, 440),
            new Vector2(540, 270), new Vector2(758, 270)
        };

        private readonly Tower[] towers = new Tower[4];
        private readonly Blob[] blobs = new Blob[6];
        private int coins, lives, wave, spawned, resolved;
        private float spawnTimer;
        private bool waveRunning, won;

        public void Setup()
        {
            Window.SetSize(800, 600);
            Window.SetTitle("Blob Siege");
            Window.TargetFPS = 60;
            Reset();
        }

        private void Reset()
        {
            towers[0] = new Tower(180, 225);
            towers[1] = new Tower(338, 300);
            towers[2] = new Tower(425, 385);
            towers[3] = new Tower(612, 328);
            coins = 60;
            lives = 5;
            wave = 0;
            spawned = 0;
            resolved = 0;
            spawnTimer = 0;
            waveRunning = false;
            won = false;
        }

        public void Update()
        {
            if (Input.IsKeyboardKeyPressed(KeyboardKey.R)) Reset();
            if (lives > 0 && !won)
            {
                if (Input.IsMouseButtonPressed(MouseButton.Left))
                    BuildTower(Input.GetMousePosition());

                if (!waveRunning && Input.IsKeyboardKeyPressed(KeyboardKey.Space))
                    StartWave();

                if (waveRunning) PlayWave(Math.Min(Time.DeltaTime, 0.05f));
            }

            Render();
        }

        private void BuildTower(Vector2 cursor)
        {
            for (int i = 0; i < towers.Length; i++)
            {
                if (towers[i].TryBuild(cursor, coins))
                {
                    coins -= Tower.Cost;
                    return;
                }
            }
        }

        private void StartWave()
        {
            wave++;
            spawned = 0;
            resolved = 0;
            spawnTimer = 0;
            waveRunning = true;
        }

        private void PlayWave(float elapsed)
        {
            spawnTimer -= elapsed;
            if (spawned < blobs.Length && spawnTimer <= 0)
            {
                // Each wave increases both blob health and movement speed.
                blobs[spawned] = new Blob(path[0], wave + 1, 72 + wave * 12);
                spawned++;
                spawnTimer += 0.95f;
            }

            for (int i = 0; i < spawned; i++)
            {
                Blob blob = blobs[i];
                if (!blob.Active) continue;
                blob.Move(path, elapsed);
                if (blob.Escaped)
                {
                    lives--;
                    resolved++;
                    if (lives == 0) return;
                }
            }

            // A tower reports a kill only when its hit removes the last health point.
            for (int i = 0; i < towers.Length; i++)
            {
                if (towers[i].Shoot(blobs, spawned, elapsed))
                {
                    coins += 6;
                    resolved++;
                }
            }

            if (resolved == blobs.Length)
            {
                waveRunning = false;
                won = wave == TotalWaves;
            }
        }

        private void Render()
        {
            Window.ClearBackground(new Color("#15242B"));
            Draw.SetLineColor("#53634D");
            Draw.SetLineSize(46);
            for (int i = 1; i < path.Length; i++)
                Draw.Line(path[i - 1], path[i]);

            Draw.SetLineSize(0);
            Draw.SetFillColor("#F2C968");
            Draw.Circle(path[path.Length - 1], 24);

            // Preview the targeting radius before the player spends coins.
            Vector2 cursor = Input.GetMousePosition();
            for (int i = 0; i < towers.Length; i++)
            {
                Tower tower = towers[i];
                if (Vector2.Distance(cursor, tower.Position) <= Tower.PadRadius)
                {
                    Draw.SetFillColor(98, 198, 255, 35);
                    Draw.Circle(tower.Position, Tower.Range);
                }
            }

            for (int i = 0; i < towers.Length; i++)
            {
                Tower tower = towers[i];
                Draw.SetFillColor(tower.Built ? "#62C6FF" : "#36515C");
                Draw.Circle(tower.Position, Tower.PadRadius);
                if (!tower.Built)
                    Label(Tower.Cost.ToString(), tower.Position.X - 11, tower.Position.Y - 10, 20);

                if (tower.Flash > 0 && waveRunning && lives > 0)
                {
                    Draw.SetLineColor("#A8E9FF");
                    Draw.SetLineSize(3);
                    Draw.Line(tower.Position, tower.HitPoint);
                    Draw.SetLineSize(0);
                }
            }

            for (int i = 0; i < spawned; i++)
            {
                if (!blobs[i].Active) continue;
                Draw.SetFillColor("#9CE05B");
                Draw.Circle(blobs[i].Position, 12);
            }

            Label("BLOB SIEGE", 20, 16, 28);
            Label("Coins " + coins, 310, 20, 22);
            Label("Base " + lives + "/5", 480, 20, 22);
            Label("Wave " + wave + "/" + TotalWaves, 635, 20, 22);
            Label("Click a pad to build    Space: start wave    R: restart", 20, 55, 18);
            Label("BASE", 733, 306, 17);

            if (lives == 0 || won)
            {
                Draw.SetFillColor("#101A21");
                Draw.Rectangle(230, 222, 340, 120);
                Label(won ? "SIEGE SURVIVED" : "BASE OVERRUN", 260, 242, 30);
                Label("Press R to restart", 260, 292, 21);
            }
            else if (!waveRunning)
            {
                Label("Build towers, then press Space for wave " + (wave + 1) + ".", 20, 548, 21);
            }
        }

        private void Label(string message, float x, float y, int size)
        {
            Text.Color = Color.White;
            Text.Size = size;
            Text.Draw(message, x, y);
        }
    }
}
