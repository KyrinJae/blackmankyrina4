using System.Numerics;

namespace MohawkGame2D
{
    public class Blob
    {
        private readonly float speed;
        private int waypoint = 1;

        public Vector2 Position { get; private set; }
        public int Health { get; private set; }
        public bool Escaped { get; private set; }
        public bool Active => Health > 0 && !Escaped;

        public Blob(Vector2 start, int health, float speed)
        {
            Position = start;
            Health = health;
            this.speed = speed;
        }

        public void Move(Vector2[] path, float elapsed)
        {
            Vector2 direction = path[waypoint] - Position;
            float distance = speed * elapsed;

            // Snap to each corner so the blob stays on the road.
            if (direction.Length() <= distance)
            {
                Position = path[waypoint];
                waypoint++;
                Escaped = waypoint == path.Length;
                return;
            }

            Position += Vector2.Normalize(direction) * distance;
        }

        public bool TakeHit()
        {
            Health--;
            return Health == 0;
        }
    }
}
