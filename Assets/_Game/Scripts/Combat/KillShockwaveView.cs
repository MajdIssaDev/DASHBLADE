using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Placeholder kill shockwave (F09, until F08): a thin ring outline that a killed enemy's <see cref="DashTarget"/>
    /// spawns at the kill position. It grows and fades out on game time following a <see cref="ShockwaveTimeline"/>,
    /// independent of the enemy, then removes its own GameObject. Line thickness, material and draw order are set on
    /// the LineRenderer (like the Turret warning ring); it has no collider, so it is only a picture.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(LineRenderer))]
    public sealed class KillShockwaveView : MonoBehaviour
    {
        private const int Segments = 64;

        private readonly Vector3[] points = new Vector3[Segments];
        private LineRenderer line;
        private ShockwaveTimeline timeline;
        private Color colour;
        private float elapsed;
        private int playFrame = -1;

        private void Awake()
        {
            line = GetComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.loop = true;
            line.positionCount = Segments;
            line.enabled = false;
        }

        /// <summary>
        /// Starts the ring: it follows <paramref name="timeline"/> in <paramref name="colour"/> (alpha fading out), and
        /// the GameObject is removed when the timeline is finished. Without a ring it is removed at once.
        /// </summary>
        public void Play(ShockwaveTimeline timeline, Color colour)
        {
            if (timeline == null || !timeline.HasRing)
            {
                Destroy(gameObject);
                return;
            }

            this.timeline = timeline;
            this.colour = colour;
            elapsed = 0f;
            playFrame = Time.frameCount;
            line.enabled = true;
            Apply();
        }

        private void Update()
        {
            // This frame's time passed before the kill, so the ring starts counting on the next frame (like the flash).
            if (timeline == null || Time.frameCount == playFrame)
            {
                return;
            }

            elapsed += Time.deltaTime;
            Apply();
        }

        /// <summary>Draws the ring for the time since the kill, and removes it when done.</summary>
        private void Apply()
        {
            // The line is drawn centred on its path, so the path runs half a line thickness inside the outer edge.
            float radius = Mathf.Max(0f, (timeline.Width(elapsed) - line.widthMultiplier) * 0.5f);
            for (int i = 0; i < Segments; i++)
            {
                float angle = i * (2f * Mathf.PI / Segments);
                points[i] = new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius, 0f);
            }

            line.SetPositions(points);

            Color shown = timeline.Colour(elapsed, colour);
            line.startColor = shown;
            line.endColor = shown;

            if (timeline.IsFinished(elapsed))
            {
                Destroy(gameObject);
            }
        }
    }
}
