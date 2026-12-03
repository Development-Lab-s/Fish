using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Reference
{
    // 관성: 회전하면 그 방향으로 밀리고, 스프링처럼 가운데로 복귀
    [CreateAssetMenu(menuName = "SO/Reel/Reference/Inertia")]
    public class InertiaReferenceSO : ReferenceStrategySO
    {
        [SerializeField] private float home = 0.5f;
        [SerializeField] private float push = 0.0005f;
        [SerializeField] private float spring = 4f;
        [SerializeField] private float damping = 3f;

        public override void Begin(ReelBoard board) => Add(board, home);

        public override void Tick(ReelBoard board, float rotation, float dt)
        {
            foreach (ReferencePoint r in board.References)
            {
                r.Velocity += rotation * push;
                r.Velocity += (r.Home - r.Position) * spring * dt;
                r.Velocity -= r.Velocity * damping * dt;
                r.Position = Mathf.Clamp01(r.Position + r.Velocity * dt);
            }
        }
    }
}
