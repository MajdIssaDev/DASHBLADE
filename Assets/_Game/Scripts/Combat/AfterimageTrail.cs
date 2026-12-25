using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Decides how many afterimages a dash has left behind (F08b): one at its start, then one per spacing it has
    /// started. A dash that does not move leaves none.
    /// </summary>
    public static class AfterimageTrail
    {
        // Absorbs float rounding in the measured distance, so a full 5-unit dash never counts as slightly more.
        private const float Rounding = 0.001f;

        /// <summary>How many afterimages are due once the dash has covered <paramref name="travelled"/> units.</summary>
        public static int DueCount(float travelled, float spacing)
        {
            return spacing <= 0f || travelled <= 0f ? 0 : Mathf.Max(1, Mathf.CeilToInt(travelled / spacing - Rounding));
        }
    }
}
