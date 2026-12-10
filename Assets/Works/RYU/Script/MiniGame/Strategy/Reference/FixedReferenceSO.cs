using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Reference
{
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
