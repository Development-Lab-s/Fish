using UnityEngine;
using Works.RYU.Script.MiniGame.Board;

namespace Works.RYU.Script.MiniGame.Strategy.Reference
{
    public abstract class ReferenceStrategySO : ScriptableObject
    {
        public abstract void Begin(ReelBoard board);
        public virtual void Tick(ReelBoard board, float rotation, float dt) { }

        protected static void Add(ReelBoard board, float pos) =>
            board.References.Add(new ReferencePoint { Position = pos, Home = pos });
    }
}
