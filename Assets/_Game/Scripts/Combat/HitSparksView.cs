using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Draws one <see cref="SparkBurst"/> and then removes itself (F08b). It runs on game time, so the pause freezes it,
    /// and it has no collider: it is only a picture.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HitSparksView : MonoBehaviour
    {
        [Tooltip("One shard, pointing right. It is copied once for every other shard of the burst.")]
        [SerializeField] private SpriteRenderer shard;

        private SpriteRenderer[] shards;
        private SparkBurst burst;
        private float elapsed;
        private int playFrame = -1;

        /// <summary>Starts the burst with shards <paramref name="shardLength"/> units long.</summary>
        public void Play(SparkBurst burst, float shardLength)
        {
            if (shard == null)
            {
                Debug.LogError($"{nameof(HitSparksView)} on '{name}' has no Shard assigned.", this);
            }

            if (shard == null || burst == null || burst.Count == 0)
            {
                Destroy(gameObject);
                return;
            }

            if (shard.sprite == null)
            {
                Debug.LogError($"The Shard of {nameof(HitSparksView)} on '{name}' has no sprite.", this);
            }

            this.burst = burst;
            playFrame = Time.frameCount;
            float scale = shard.sprite != null ? shardLength / shard.sprite.bounds.size.x : 1f;

            shards = new SpriteRenderer[burst.Count];
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i] = i == 0 ? shard : Instantiate(shard, transform);
                shards[i].transform.localRotation = Quaternion.Euler(0f, 0f, burst.Angle(i));
                shards[i].transform.localScale = new Vector3(scale, scale, 1f);
            }

            Apply();
        }

        private void Update()
        {
            // This frame's time passed before the hit, so the sparks start flying on the next frame (like the flash).
            if (burst == null || Time.frameCount == playFrame)
            {
                return;
            }

            elapsed += Time.deltaTime;
            Apply();
        }

        private void Apply()
        {
            float alpha = burst.Alpha(elapsed);
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i].transform.localPosition = burst.Offset(i, elapsed);
                Color colour = shards[i].color;
                colour.a = alpha;
                shards[i].color = colour;
            }

            if (burst.IsFinished(elapsed))
            {
                Destroy(gameObject);
            }
        }
    }
}
