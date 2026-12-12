using UnityEngine;

namespace Works.SUH._Scripts.Environment.Data
{
    [CreateAssetMenu(fileName = "New DayCycle SO", menuName = "SO/Environment/DayCycle", order = 0)]
    public sealed class DayCycleSO : ScriptableObject
    {
        [field: SerializeField] public float cycleSeconds { get; private set; } = 300f;
        [field: SerializeField] public float startPhase { get; private set; } = 0.3f;
        [field: SerializeField] public float noonTilt { get; private set; } = 30f;
        [field: SerializeField] public float moonLead { get; private set; } = 0.15f;
        [field: SerializeField] public float stageKeep { get; private set; } = 0.35f;
        [field: SerializeField] public float nightDepth { get; private set; } = 25f;
        [field: SerializeField] public float lightFadeAngle { get; private set; } = 6f;
        [field: SerializeField] public float nightShadow { get; private set; } = 0.5f;
        [field: SerializeField] public float environmentRefresh { get; private set; } = 1f;
        [field: SerializeField] public SkyMoment[] moments { get; private set; }

        public SkyMoment Sample(float phase)
        {
            int next = 0;
            while (next < moments.Length && moments[next].phase <= phase)
                next++;

            SkyMoment from = moments[(next + moments.Length - 1) % moments.Length];
            SkyMoment to = moments[next % moments.Length];
            float span = Mathf.Repeat(to.phase - from.phase, 1f);
            return SkyMoment.Lerp(from, to, Mathf.Repeat(phase - from.phase, 1f) / span);
        }
    }
}
