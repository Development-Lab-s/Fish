using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.EventChannel.SO
{
    public readonly struct CatchResult
    {
        public readonly FishDataSO Data;
        public readonly CaughtFish Fish;

        public CatchResult(FishDataSO data, CaughtFish fish)
        {
            Data = data;
            Fish = fish;
        }
    }

    [CreateAssetMenu(fileName = "FishCaughtEventSO", menuName = "SO/Event/FishCaughtEventSO")]
    public class FishCaughtEventSO : GameEventSOGeneric<CatchResult> { }
}
