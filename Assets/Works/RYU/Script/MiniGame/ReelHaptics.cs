using DevLib.ServiceLocator;
using UnityEngine;
using Works.RYU.Script.Sound;

namespace Works.RYU.Script.MiniGame
{
    public class ReelHaptics : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private FishingSoundsSO sounds;

        private const float NotchDeg = 45f;
        private const float WarnRatio = 0.8f;
        private const float WarnInterval = 0.7f;
        private const int DragChannel = 1;
        private static readonly long[] RedPattern = { 35, 20, 35 };
        private static readonly long[] WarnPattern = { 8, 60, 8 };
        private static readonly long[] YellowPattern = { 120, 50, 180 };

        private IAudioService _audio;
        private float _notch;
        private float _warnTimer;
        private float _quietUntil;
        private bool _dragOn;

        private void Start() => _audio = ServiceLocator.Get<IAudioService>();

        private void LateUpdate()
        {
            if (!miniGame.IsPlaying)
            {
                _notch = 0f;
                _warnTimer = 0f;
                SetDrag(false);
                return;
            }

            if (miniGame.YellowHit)
            {
                Vibration.VibratePattern(YellowPattern);
                _audio.PlaySfx(sounds.Hook);
                _quietUntil = Time.time + 0.3f;
            }

            _notch += Mathf.Abs(miniGame.LastRotation);
            while (_notch >= NotchDeg)
            {
                _notch -= NotchDeg;
                if (Time.time < _quietUntil) continue;
                if (miniGame.LastJudge < 0f)
                {
                    Vibration.Vibrate(10);
                    _audio.PlaySfx(sounds.ReelGreen);
                }
                else if (miniGame.LastJudge > 0f)
                {
                    Vibration.VibratePattern(RedPattern);
                    _audio.PlaySfx(sounds.ReelRed);
                }
            }

            SetDrag(miniGame.LastJudge > 0f);

            if (miniGame.Gauge > miniGame.GaugeMax * WarnRatio)
            {
                _warnTimer -= Time.deltaTime;
                if (_warnTimer <= 0f)
                {
                    _warnTimer = WarnInterval;
                    Vibration.VibratePattern(WarnPattern);
                }
            }
        }

        private void SetDrag(bool on)
        {
            if (on == _dragOn) return;
            _dragOn = on;
            if (on) _audio.PlaySfx(sounds.Drag, DragChannel);
            else _audio.StopSfx(DragChannel);
        }
    }
}
