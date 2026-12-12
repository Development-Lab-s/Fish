using System;

namespace Works.RYU.Script.Services.GoldService
{
    public interface IGoldService
    {
        public int Gold { get; }
        public event Action OnChanged;
        public void AddGold(int gold);
        public bool MinusGold(int gold);
    }
}
