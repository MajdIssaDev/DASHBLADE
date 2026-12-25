using Dashblade.Combat;
using NUnit.Framework;
using UnityEngine;

namespace Dashblade.Tests.EditMode
{
    /// <summary>F08b: the sparks of a hit. Values from the spec: 8 for an enemy, 4 for a shot, 1.5 units, 0.3 seconds.</summary>
    public sealed class SparkBurstTests
    {
        private const float Time = 0.3f;
        private const float Distance = 1.5f;
        private const float StartAngle = 20f;

        private static SparkBurst Burst(bool countsAsKill)
        {
            return SparkBurst.ForTarget(countsAsKill, 8, 4, Time, Distance, StartAngle);
        }

        [Test]
        public void Enemy_GetsEight_ShotGetsFour()
        {
            Assert.That(Burst(true).Count, Is.EqualTo(8));
            Assert.That(Burst(false).Count, Is.EqualTo(4));
        }

        [Test]
        public void Shards_FlyApartEvenly()
        {
            SparkBurst burst = Burst(true);
            Assert.That(burst.Angle(0), Is.EqualTo(StartAngle).Within(0.001f));
            Assert.That(burst.Angle(1), Is.EqualTo(StartAngle + 45f).Within(0.001f));
            Assert.That(burst.Angle(7), Is.EqualTo(StartAngle + 315f).Within(0.001f));
            Assert.That(Burst(false).Angle(1), Is.EqualTo(StartAngle + 90f).Within(0.001f));
        }

        [Test]
        public void Shards_ReachTheFullDistanceWhenTheTimeEnds()
        {
            SparkBurst burst = Burst(true);
            Assert.That(burst.Offset(3, 0f), Is.EqualTo(Vector2.zero));
            Assert.That(burst.Offset(3, 0.15f).magnitude, Is.EqualTo(0.75f).Within(0.0001f));
            Assert.That(burst.Offset(3, Time).magnitude, Is.EqualTo(Distance).Within(0.0001f));
            Assert.That(burst.Offset(3, 9f).magnitude, Is.EqualTo(Distance).Within(0.0001f), "Never further");

            Vector2 end = burst.Offset(3, Time);
            Assert.That(Mathf.Atan2(end.y, end.x) * Mathf.Rad2Deg, Is.EqualTo(burst.Angle(3)).Within(0.01f), "Flies the way it points");
        }

        [Test]
        public void Shards_FadeToNothing_ThenFinish()
        {
            SparkBurst burst = Burst(true);
            Assert.That(burst.Alpha(0f), Is.EqualTo(1f));
            Assert.That(burst.Alpha(0.15f), Is.EqualTo(0.5f).Within(0.0001f));
            Assert.That(burst.Alpha(Time), Is.EqualTo(0f).Within(0.0001f));
            Assert.That(burst.IsFinished(0.29f), Is.False);
            Assert.That(burst.IsFinished(Time), Is.True);
        }

        [Test]
        public void ZeroTimeOrCount_HasNoShards()
        {
            Assert.That(new SparkBurst(8, 0f, Distance, 0f).Count, Is.EqualTo(0));
            Assert.That(new SparkBurst(0, Time, Distance, 0f).Count, Is.EqualTo(0));
            Assert.That(new SparkBurst(8, 0f, Distance, 0f).IsFinished(0f), Is.True);
        }
    }
}
