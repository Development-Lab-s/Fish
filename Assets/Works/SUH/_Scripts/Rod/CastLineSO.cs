using UnityEngine;

namespace Works.SUH._Scripts.Rod
{
    [CreateAssetMenu(fileName = "CastLineData", menuName = "SUH/Rod/CastLineData")]
    public class CastLineSO : ScriptableObject
    {
        [field: SerializeField] public float MinCastDistance { get; private set; } = 6f;
        [field: SerializeField] public float MaxCastDistance { get; private set; } = 24f;
        [field: SerializeField] public float MinFlightTime { get; private set; } = 0.55f;
        [field: SerializeField] public float FlightTimePerMeter { get; private set; } = 0.045f;
        [field: SerializeField] public float Gravity { get; private set; } = 9.81f;

        [field: SerializeField] public float BobAmplitude { get; private set; } = 0.025f;
        [field: SerializeField] public float BobFrequency { get; private set; } = 1.6f;
        [field: SerializeField] public float NibbleDepth { get; private set; } = 0.08f;
        [field: SerializeField] public float BiteDepth { get; private set; } = 0.35f;
        [field: SerializeField] public float TugRecovery { get; private set; } = 5f;
        [field: SerializeField] public float HookedDepth { get; private set; } = 0.6f;
        [field: SerializeField] public float SwimRadius { get; private set; } = 2.5f;
        [field: SerializeField] public float SwimSpeed { get; private set; } = 0.6f;

        [field: SerializeField] public float ReelSpeed { get; private set; } = 5f;
        [field: SerializeField] public float YankSpeed { get; private set; } = 22f;
        [field: SerializeField] public float StowDistance { get; private set; } = 1.2f;

        [field: SerializeField] public float FlightSag { get; private set; } = 0.02f;
        [field: SerializeField] public float SlackSag { get; private set; } = 0.12f;
        [field: SerializeField] public float TautSag { get; private set; } = 0.004f;
        [field: SerializeField] public float SagSharpness { get; private set; } = 6f;

        [field: SerializeField] public float SegmentLength { get; private set; } = 0.6f;
        [field: SerializeField] public int MinSegments { get; private set; } = 6;
        [field: SerializeField] public int MaxSegments { get; private set; } = 32;
    }
}
