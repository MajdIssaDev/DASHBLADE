using System.Collections.Generic;
using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>A body as the drag sees it (F12): a circle in the world.</summary>
    public readonly struct BodyCircle
    {
        public BodyCircle(Vector2 centre, float radius)
        {
            Centre = centre;
            Radius = radius;
        }

        public Vector2 Centre { get; }

        public float Radius { get; }
    }

    /// <summary>
    /// How fast the hero walks over the bodies of killed enemies (F12).
    /// </summary>
    public static class BodyDragRules
    {
        /// <summary>
        /// The share of the walking speed that is left: <paramref name="speedOverBody"/> while <paramref name="hero"/>
        /// overlaps at least one of <paramref name="bodies"/>, otherwise 1. Several bodies slow no more than one.
        /// </summary>
        public static float Factor(BodyCircle hero, IReadOnlyList<BodyCircle> bodies, float speedOverBody)
        {
            for (int i = 0; i < bodies.Count; i++)
            {
                float radii = hero.Radius + bodies[i].Radius;
                if ((bodies[i].Centre - hero.Centre).sqrMagnitude < radii * radii)
                {
                    return speedOverBody;
                }
            }

            return 1f;
        }
    }
}
