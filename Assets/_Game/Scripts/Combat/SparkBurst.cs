using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// The movement of one burst of hit sparks (F08b): evenly spread shards that fly outwards at constant speed and
    /// fade out over the burst's time.
    /// </summary>
    public sealed class SparkBurst
    {
        private readonly float time;
        private readonly float distance;
        private readonly float startAngle;

        /// <summary>A burst without a time or without shards is no burst: its <see cref="Count"/> is 0.</summary>
        public SparkBurst(int count, float time, float distance, float startAngle)
        {
            Count = time > 0f ? Mathf.Max(0, count) : 0;
            this.time = time;
            this.distance = distance;
            this.startAngle = startAngle;
        }

        /// <summary>How many shards fly; 0 when there is no burst.</summary>
        public int Count { get; }

        /// <summary>The burst for a destroyed enemy or a destroyed projectile.</summary>
        public static SparkBurst ForTarget(bool countsAsKill, int enemyCount, int shotCount, float time, float distance, float startAngle)
        {
            return new SparkBurst(countsAsKill ? enemyCount : shotCount, time, distance, startAngle);
        }

        /// <summary>Direction of a shard, in degrees counter-clockwise from +X.</summary>
        public float Angle(int index)
        {
            return startAngle + index * (360f / Count);
        }

        /// <summary>Where a shard is, from the centre of the burst.</summary>
        public Vector2 Offset(int index, float elapsed)
        {
            float angle = Angle(index) * Mathf.Deg2Rad;
            return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (distance * Progress(elapsed));
        }

        /// <summary>Opacity of every shard: 1 at the hit, falling linearly to 0 when the time ends.</summary>
        public float Alpha(float elapsed)
        {
            return 1f - Progress(elapsed);
        }

        public bool IsFinished(float elapsed)
        {
            // The small allowance absorbs float rounding in summed frame times (as in DeathFadeTimer).
            return Count == 0 || elapsed >= time - 1e-5f;
        }

        private float Progress(float elapsed)
        {
            return time > 0f ? Mathf.Clamp01(elapsed / time) : 1f;
        }
    }
}
