using DevLib.ServiceLocator;
using UnityEngine;
using Works.RYU.Script.Sound;

namespace Works.RYU.Script.MiniGame
{
    // 릴 미니게임 미세진동 + 효과음 (프로토타입과 같은 값). ReelArcView처럼 미니게임 값을 읽기만 한다.
    // - 릴을 45도 돌릴 때마다: 초록이면 '딱'(짧게), 빨강이면 '드드득'
    // - 빨강으로 감는 동안 드랙 '지이익'
    // - 게이지가 80%를 넘으면 0.7초마다 경고
    public class ReelHaptics : MonoBehaviour
    {
        [SerializeField] private ReelMiniGame miniGame;
        [SerializeField] private FishingSoundsSO sounds;

        private const float NotchDeg = 45f;
        private const float WarnRatio = 0.8f;
        private const float WarnInterval = 0.7f;
        private const int DragChannel = 1;   // 반복 소리라 채널로 잡아두고 끔
        private static readonly long[] RedPattern = { 35, 20, 35 };
        private static readonly long[] WarnPattern = { 8, 60, 8 };

        private IAudioService _audio;
        private float _notch;
        private float _warnTimer;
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

            _notch += Mathf.Abs(miniGame.LastRotation);
            while (_notch >= NotchDeg)
            {
                _notch -= NotchDeg;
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
