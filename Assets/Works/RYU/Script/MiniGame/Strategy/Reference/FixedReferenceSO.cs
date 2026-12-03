using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Reference
{
    // 새싹(0) / 기본(0.5) / 쌍둥이(0.35, 0.65)
    [CreateAssetMenu(menuName = "SO/Reel/Reference/Fixed")]
    public class FixedReferenceSO : ReferenceStrategySO
    {
        [SerializeField] private float[] positions = { 0.5f };

        public override void Begin(ReelBoard board)
        {
            foreach (float p in positions) Add(board, p);
        }
    }
}
