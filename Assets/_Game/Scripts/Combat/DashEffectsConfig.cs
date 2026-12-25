using UnityEngine;

namespace Dashblade.Combat
{
    /// <summary>
    /// Tuning numbers for what a dash looks like (F08b): its afterimages and its slash arc. The asset lives at
    /// Assets/_Game/Config/DashEffectsConfig.asset. None of them changes how the dash plays.
    /// </summary>
    [CreateAssetMenu(fileName = "DashEffectsConfig", menuName = "Dashblade/Dash Effects Config")]
    public sealed class DashEffectsConfig : ScriptableObject
    {
        [Tooltip("Units between two afterimages; the first one is where the dash starts. 0 = no afterimages.")]
        [Min(0f)]
        [SerializeField] private float afterimageSpacing = 1f;

        [Tooltip("Seconds each afterimage takes to fade out, from the moment it appears.")]
        [Min(0f)]
        [SerializeField] private float afterimageTime = 0.25f;

        [Tooltip("Colour of an afterimage when it appears: cyan, the style's colour for the dash.")]
        [SerializeField] private Color afterimageColour = new Color32(0x2D, 0xE2, 0xE6, 0xFF);

        [Tooltip("The hero's shape in one flat colour: Assets/_Game/Prefabs/Afterimage.prefab.")]
        [SerializeField] private FadingSpriteView afterimagePrefab;

        [Tooltip("Seconds the slash arc takes to fade out, from the first hit of a dash.")]
        [Min(0f)]
        [SerializeField] private float slashTime = 0.15f;

        [Tooltip("The arc shown in front of the hero at the first hit of a dash: Assets/_Game/Prefabs/SlashArc.prefab.")]
        [SerializeField] private FadingSpriteView slashPrefab;

        public float AfterimageSpacing => afterimageSpacing;
        public float AfterimageTime => afterimageTime;
        public Color AfterimageColour => afterimageColour;
        public FadingSpriteView AfterimagePrefab => afterimagePrefab;
        public float SlashTime => slashTime;
        public FadingSpriteView SlashPrefab => slashPrefab;
    }
}
