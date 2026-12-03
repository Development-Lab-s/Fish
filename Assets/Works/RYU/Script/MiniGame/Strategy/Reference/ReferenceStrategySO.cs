using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Reference
{
    // 기준선이 어떻게 움직이는가. SO 에셋은 여러 곳이 공유하므로 상태는 ReelBoard에만 둔다.
    public abstract class ReferenceStrategySO : ScriptableObject
    {
        public abstract void Begin(ReelBoard board);
        public virtual void Tick(ReelBoard board, float rotation, float dt) { }

        protected static void Add(ReelBoard board, float pos) =>
            board.References.Add(new ReferencePoint { Position = pos, Home = pos });
    }
}
