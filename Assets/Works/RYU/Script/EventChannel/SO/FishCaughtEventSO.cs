using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.EventChannel.SO
{
    public readonly struct CatchResult
    {
        public readonly FishDataSO Data;
        public readonly CaughtFish Fish;
        public readonly bool IsNew;
        public readonly bool IsRecord;

        public CatchResult(FishDataSO data, CaughtFish fish, bool isNew, bool isRecord)
        {
            Data = data;
            Fish = fish;
            IsNew = isNew;
            IsRecord = isRecord;
        }
    }

    [CreateAssetMenu(fileName = "FishCaughtEventSO", menuName = "SO/Event/FishCaughtEventSO")]
    public class FishCaughtEventSO : GameEventSOGeneric<CatchResult> { }
}
