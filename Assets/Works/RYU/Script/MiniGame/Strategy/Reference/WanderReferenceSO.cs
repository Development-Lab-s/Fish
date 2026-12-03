using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Reference
{
    // 떠돌이 / 역전: 기준선이 저절로 왕복
    [CreateAssetMenu(menuName = "SO/Reel/Reference/Wander")]
    public class WanderReferenceSO : ReferenceStrategySO
    {
        [SerializeField] private float center = 0.5f;
        [SerializeField] private float amplitude = 0.35f;
        [SerializeField] private float speed = 1f;

        public override void Begin(ReelBoard board) => Add(board, center);

        public override void Tick(ReelBoard board, float rotation, float dt)
        {
            foreach (ReferencePoint r in board.References)
                r.Position = r.Home + amplitude * Mathf.Sin(board.Time * speed);
        }
    }
}
