using UnityEngine;

namespace Works.RYU.Script.MiniGame
{
    public class ReelSplash : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private Transform lure;
        [SerializeField] private Transform water;
        [SerializeField] private ParticleSystem splash;

        private const float NotchDeg = 45f;
        private const int BurstCount = 14;

        private float _notch;

        private void LateUpdate()
        {
            if (!miniGame.IsPlaying || !lure.gameObject.activeInHierarchy)
            {
                _notch = 0f;
                return;
            }

            _notch += Mathf.Abs(miniGame.LastRotation);
            if (_notch < NotchDeg) return;
            _notch %= NotchDeg;

            Vector3 position = lure.position;
            position.y = water.position.y;
            splash.transform.position = position;
            splash.Emit(BurstCount);
        }
    }
}
