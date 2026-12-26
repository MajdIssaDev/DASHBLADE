using System;
using System.Collections.Generic;
using UnityEngine;

namespace Dashblade.Enemies
{
    /// <summary>
    /// When a Charger is stuck, and which way it charges then: one that touches a wall or pillar and has no room
    /// towards the hero (<c>Docs/Specs/fix-stuck-chargers.md</c>). It takes the shortest charge that ends with a clear
    /// path to the hero; if no charge does, the one that ends closest to the hero at a spot it has not visited yet, so
    /// it does not go back and forth. Every charge still runs to a wall or pillar.
    /// </summary>
    public static class ChargerWayOut
    {
        // Less room than this, in units, is no charge anyone can see. A lane almost along a pillar's face has a few
        // hundredths, because a charge stops a small skin before the pillar.
        private const float StuckRoom = 0.1f;

        // One direction every 10 degrees. Not a tuning value: twice as many gave no better ways out.
        private const int Directions = 36;

        // Two charges (or two ends) this close, in units, count as equal; then the first one is kept.
        private const float SameLength = 0.01f;

        /// <summary>
        /// True if the Charger cannot (visibly) move along its lane. A very short charge that does reach the hero is
        /// still a charge.
        /// </summary>
        /// <param name="room">How far the Charger can go along its lane.</param>
        /// <param name="distanceToHero">Distance between the two centres.</param>
        /// <param name="reach">Distance between the two centres at which they touch.</param>
        public static bool IsStuck(float room, float distanceToHero, float reach)
        {
            return room <= 0f || (room < StuckRoom && room < distanceToHero - reach);
        }

        /// <summary>
        /// Picks the direction. The first one tried is to the right, then counter-clockwise, so the same situation
        /// always gives the same answer. False if no direction has <paramref name="minLength"/> of room.
        /// </summary>
        /// <param name="from">The Charger's centre.</param>
        /// <param name="hero">The hero's centre.</param>
        /// <param name="reach">Distance between the two centres at which they touch.</param>
        /// <param name="minLength">Shorter charges are not taken; an end this close to a visited spot counts as visited.</param>
        /// <param name="laneLength">How far the Charger can go from a point along a unit vector before it touches a wall.</param>
        /// <param name="direction">The picked direction, a unit vector.</param>
        /// <param name="visited">
        /// This Charger's memory: where its ways out started and ended since one of them last had a clear path (a normal
        /// charge does not change it). Pass the same list each time; this method fills and empties it.
        /// </param>
        public static bool TryPick(
            Vector2 from,
            Vector2 hero,
            float reach,
            float minLength,
            Func<Vector2, Vector2, float> laneLength,
            out Vector2 direction,
            List<Vector2> visited = null)
        {
            var shortestClear = Choice.None;
            var closestNew = Choice.None;
            var closest = Choice.None;

            for (int i = 0; i < Directions; i++)
            {
                float angle = i * (2f * Mathf.PI / Directions);
                var candidate = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
                float length = laneLength(from, candidate);
                if (length < minLength)
                {
                    continue;
                }

                Vector2 end = from + (candidate * length);
                if (HasClearPath(end, hero, reach, laneLength))
                {
                    shortestClear.TakeIfBetter(length, candidate, end);
                    continue;
                }

                float toHero = (hero - end).magnitude;
                closest.TakeIfBetter(toHero, candidate, end);
                if (!IsVisited(end, visited, minLength))
                {
                    closestNew.TakeIfBetter(toHero, candidate, end);
                }
            }

            if (shortestClear.Found)
            {
                visited?.Clear();
                direction = shortestClear.Direction;
                return true;
            }

            if (!closestNew.Found)
            {
                // Every end was visited: start again.
                visited?.Clear();
                closestNew = closest;
            }

            if (closestNew.Found && visited != null)
            {
                visited.Add(from);
                visited.Add(closestNew.End);
            }

            direction = closestNew.Direction;
            return closestNew.Found;
        }

        /// <summary>True if a charge from <paramref name="from"/> straight at the hero touches the hero before a wall.</summary>
        private static bool HasClearPath(Vector2 from, Vector2 hero, float reach, Func<Vector2, Vector2, float> laneLength)
        {
            Vector2 toHero = hero - from;
            float distance = toHero.magnitude;
            return distance <= reach || laneLength(from, toHero / distance) >= distance - reach;
        }

        private static bool IsVisited(Vector2 end, List<Vector2> visited, float within)
        {
            if (visited == null)
            {
                return false;
            }

            foreach (Vector2 spot in visited)
            {
                if ((spot - end).sqrMagnitude < within * within)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>The best charge so far: the one with the lowest score.</summary>
        private struct Choice
        {
            private float score;

            public static Choice None => new Choice { score = float.PositiveInfinity };

            public bool Found { get; private set; }

            public Vector2 Direction { get; private set; }

            public Vector2 End { get; private set; }

            public void TakeIfBetter(float candidateScore, Vector2 direction, Vector2 end)
            {
                if (candidateScore >= score - SameLength)
                {
                    return;
                }

                score = candidateScore;
                Direction = direction;
                End = end;
                Found = true;
            }
        }
    }
}
