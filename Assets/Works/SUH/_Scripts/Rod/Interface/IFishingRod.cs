using System;

namespace Works.SUH._Scripts.Rod.Interface
{
    public interface IFishingRod
    {
        event Action OnLanded;
        bool IsLineOut { get; }
        void Charge(float power);
        void Cast(float power);
        void Nibble();
        void Bite();
        void HookSet();
        void Tension();
        void Reel(bool on);
        void Yank();
        void Snap();
    }
}
