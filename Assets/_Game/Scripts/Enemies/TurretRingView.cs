using UnityEngine;

namespace Dashblade.Enemies
{
    /// <summary>
    /// The Turret's warning: an orange ring outline (not a filled disc) around the Turret, drawn as a closed line. Its
    /// outer edge is the given width; the ink edge (F08b) is a thicker line behind it on the same path. Colour, line
    /// thickness, material and draw order are set on the LineRenderers; draw order keeps them above the floor and the
    /// dash effects, and under the enemies and the player.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LineRenderer))]
    public sealed class TurretRingView : MonoBehaviour
    {
        private const int Segments = 64;

        [Tooltip("The ink edge: a slightly thicker line behind the ring, on the same path.")]
        [SerializeField] private LineRenderer edge;

        private readonly Vector3[] points = new Vector3[Segments];
        private LineRenderer line;
        private float shownWidth = -1f;

        /// <summary>The outer width currently drawn, in units; 0 while hidden.</summary>
        public float ShownWidth => line != null && line.enabled ? shownWidth : 0f;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            Prepare(line);
            if (edge != null)
            {
                Prepare(edge);
            }
            else
            {
                Debug.LogError($"{nameof(TurretRingView)} on '{name}' has no Edge line assigned; the ring shows without it.", this);
            }

            Hide();
        }

        /// <summary>Shows the ring with its outer edge <paramref name="outerWidth"/> units across.</summary>
        public void Show(float outerWidth)
        {
            if (line == null)
            {
                return;
            }

            if (!Mathf.Approximately(outerWidth, shownWidth))
            {
                shownWidth = outerWidth;

                // The line is drawn centred on its path, so the path runs half a line thickness inside the outer edge.
                float radius = Mathf.Max(0f, (outerWidth - line.widthMultiplier) * 0.5f);
                for (int i = 0; i < Segments; i++)
                {
                    float angle = i * (2f * Mathf.PI / Segments);
                    points[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
                }

                line.SetPositions(points);
                if (edge != null)
                {
                    edge.SetPositions(points);
                }
            }

            SetShown(true);
        }

        public void Hide()
        {
            if (line != null)
            {
                SetShown(false);
            }
        }

        private void SetShown(bool shown)
        {
            line.enabled = shown;
            if (edge != null)
            {
                edge.enabled = shown;
            }
        }

        private static void Prepare(LineRenderer ring)
        {
            ring.useWorldSpace = false;
            ring.loop = true;
            ring.positionCount = Segments;
        }
    }
}
