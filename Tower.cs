using System;
using System.Numerics;

namespace MohawkGame2D
{
    public class Tower
    {
        public const float Range = 115;
        public const float PadRadius = 24;
        public const int Cost = 30;

        private float cooldown;

        public Vector2 Position { get; }
        public bool Built { get; private set; }
        public float Flash { get; private set; }
        public Vector2 HitPoint { get; private set; }

        public Tower(float x, float y)
        {
            Position = new Vector2(x, y);
        }

        public bool TryBuild(Vector2 cursor, int coins)
        {
            if (Built || coins < Cost || Vector2.Distance(cursor, Position) > PadRadius)
                return false;

            Built = true;
            return true;
        }

        public bool Shoot(Blob[] blobs, int spawned, float elapsed)
        {
            if (!Built) return false;

            cooldown = Math.Max(0, cooldown - elapsed);
            Flash = Math.Max(0, Flash - elapsed);
            if (cooldown > 0) return false;

            // Target the earliest spawned blob whose center is within range.
            for (int i = 0; i < spawned; i++)
            {
                Blob blob = blobs[i];
                if (!blob.Active || Vector2.Distance(Position, blob.Position) > Range)
                    continue;

                cooldown = 0.55f;
                Flash = 0.12f;
                HitPoint = blob.Position;
                return blob.TakeHit();
            }

            return false;
        }
    }
}
