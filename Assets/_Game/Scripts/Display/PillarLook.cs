using UnityEngine;

namespace Dashblade.Display
{
    /// <summary>
    /// Gives a pillar one of its crack patterns at random when it appears (F08b). Only the picture differs: the pillar's
    /// collider is on the parent object and never changes.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class PillarLook : MonoBehaviour
    {
        [Tooltip("The pictures to pick from, all the same size.")]
        [SerializeField] private Sprite[] patterns = new Sprite[0];

        private void Awake()
        {
            if (patterns.Length == 0)
            {
                Debug.LogError($"{nameof(PillarLook)} on '{name}' has no Patterns assigned.", this);
                return;
            }

            if (System.Array.Exists(patterns, pattern => pattern == null))
            {
                Debug.LogError($"{nameof(PillarLook)} on '{name}' has an empty slot in its Patterns.", this);
            }

            // An empty slot keeps the picture the prefab already shows: a solid pillar is never invisible.
            Sprite picked = patterns[Random.Range(0, patterns.Length)];
            if (picked != null)
            {
                GetComponent<SpriteRenderer>().sprite = picked;
            }
        }
    }
}
