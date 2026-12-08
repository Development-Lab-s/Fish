using UnityEngine;

namespace Works.SUH._Scripts.Rod.Data
{
    [CreateAssetMenu(fileName = "New CastLine SO", menuName = "SO/Player/CastLine", order = 0)]
    public sealed class CastLineSO : ScriptableObject
    {
        [field: SerializeField] public float minCastDistance { get; private set; } = 6f;
        [field: SerializeField] public float maxCastDistance { get; private set; } = 24f;
        [field: SerializeField] public float minFlightTime { get; private set; } = 0.55f;
        [field: SerializeField] public float flightTimePerMeter { get; private set; } = 0.045f;
        [field: SerializeField] public float gravity { get; private set; } = 9.81f;

        [field: SerializeField] public float windUpTime { get; private set; } = 0.3f;
        [field: SerializeField] public float chargeShake { get; private set; } = 0.008f;
        [field: SerializeField] public float chargeShakeFrequency { get; private set; } = 38f;

        [field: SerializeField] public float bobAmplitude { get; private set; } = 0.025f;
        [field: SerializeField] public float bobFrequency { get; private set; } = 1.6f;
        [field: SerializeField] public float nibbleDepth { get; private set; } = 0.08f;
        [field: SerializeField] public float biteDepth { get; private set; } = 0.35f;
        [field: SerializeField] public float tugRecovery { get; private set; } = 5f;
        [field: SerializeField] public float hookedDepth { get; private set; } = 0.6f;
        [field: SerializeField] public float swimRadius { get; private set; } = 2.5f;
        [field: SerializeField] public float swimSpeed { get; private set; } = 0.6f;

        [field: SerializeField] public float reelSpeed { get; private set; } = 5f;
        [field: SerializeField] public float yankSpeed { get; private set; } = 22f;
        [field: SerializeField] public float stowDistance { get; private set; } = 1.2f;

        [field: SerializeField] public float flightSag { get; private set; } = 0.02f;
        [field: SerializeField] public float slackSag { get; private set; } = 0.12f;
        [field: SerializeField] public float tautSag { get; private set; } = 0.004f;
        [field: SerializeField] public float sagSharpness { get; private set; } = 6f;

        [field: SerializeField] public float segmentLength { get; private set; } = 0.6f;
        [field: SerializeField] public int minSegments { get; private set; } = 6;
        [field: SerializeField] public int maxSegments { get; private set; } = 32;
    }
}
