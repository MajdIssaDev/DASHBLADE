using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Where along a dash the hero's body overlaps another body (F12). Both bodies are circles.
    /// </summary>
    public static class BodyOverlap
    {
        /// <summary>
        /// The stretch of the path on which the two bodies overlap, in units from the start. Returns false if they never
        /// overlap. The stretch can reach past the end of the dash.
        /// </summary>
        /// <param name="start">Where the hero's centre starts.</param>
        /// <param name="direction">Unit vector of the dash.</param>
        /// <param name="centre">Centre of the other body.</param>
        /// <param name="radii">Sum of the two radii.</param>
        /// <param name="from">Where the overlap begins, when the method returns true.</param>
        /// <param name="to">Where it ends, when the method returns true.</param>
        public static bool TryGetStretch(
            Vector2 start, Vector2 direction, Vector2 centre, float radii, out float from, out float to)
        {
            from = 0f;
            to = 0f;

            Vector2 toCentre = centre - start;
            float along = Vector2.Dot(toCentre, direction);
            float beside = direction.x * toCentre.y - direction.y * toCentre.x;
            float halfSquared = radii * radii - beside * beside;
            if (!(radii > 0f) || !(halfSquared > 0f))
            {
                return false;
            }

            float half = Mathf.Sqrt(halfSquared);
            if (along + half <= 0f)
            {
                // Behind the start: the dash only moves away from it.
                return false;
            }

            from = Mathf.Max(0f, along - half);
            to = along + half;
            return true;
        }
    }
}
