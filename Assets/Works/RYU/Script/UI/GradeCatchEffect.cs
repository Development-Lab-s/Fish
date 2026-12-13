using System;
using DevLib.ServiceLocator;
using DevLib.SoundSystem.Runtime;
using DG.Tweening;
using Febucci.UI.Core;
using UnityEngine;
using UnityEngine.UI;
using Works.RYU.Script.EventChannel.SO;

namespace Works.RYU.Script.UI
{
    public class GradeCatchEffect : MonoBehaviour
    {
        [Serializable]
        private struct Style
        {
            public bool shine;
            public float shake;
            public float flash;
            public float tint;
            public float burst;
            public float slam;
            public float slow;
            public long[] vibration;
            public SoundClipSO sound;
        }

        [SerializeField] private FishCaughtEventSO fishCaughtEvent;
        [SerializeField] private UIConfigSO config;
        [SerializeField] private RectTransform shakeTarget;
        [SerializeField] private Image flash;
        [SerializeField] private Image shine;
        [SerializeField] private TypewriterCore nameTyper;
        [SerializeField] private float delay = 0.4f;
        [SerializeField] private Style[] styles;

        private Color _shineColor;
        private string[] _nameTags;
        private float _timeScale;
        private bool _slowed;
        private Style _style;
        private Sequence _sequence;

        private void Awake()
        {
            _shineColor = shine.color;
            _nameTags = nameTyper.TextAnimator.DefaultAppearancesTags;
        }

        private void OnEnable()
        {
            fishCaughtEvent.OnEventRaised += Play;
            nameTyper.onTypewriterStart.AddListener(StartName);
            nameTyper.onCharacterVisible.AddListener(SlamLetter);
            nameTyper.onTextShowed.AddListener(SlamName);
        }

        private void OnDisable()
        {
            fishCaughtEvent.OnEventRaised -= Play;
            nameTyper.onTypewriterStart.RemoveListener(StartName);
            nameTyper.onCharacterVisible.RemoveListener(SlamLetter);
            nameTyper.onTextShowed.RemoveListener(SlamName);
            Slow(false);
            _sequence?.Kill(true);
            shine.color = _shineColor;
            shine.enabled = true;
            nameTyper.TextAnimator.DefaultAppearancesTags = _nameTags;
        }

        private void Play(CatchResult result)
        {
            _style = styles[(int)result.Data.fishGrade];
            Color tint = Color.Lerp(_shineColor, config.Grade(result.Data.fishGrade).color, _style.tint);
            tint.a = _shineColor.a;
            shine.color = tint;
            shine.enabled = _style.shine;

            Restart();
            Hit(delay, 1f);
            _sequence.InsertCallback(delay, () => Feel(_style));
            if (_style.slow > 0f)
                _sequence.InsertCallback(0.15f, () => Slow(true)).InsertCallback(delay, () => Slow(false));
        }

        private void Slow(bool on)
        {
            if (on == _slowed) return;

            _slowed = on;
            if (on) _timeScale = Time.timeScale;
            DOTween.timeScale = on ? _style.slow : 1f;
            Time.timeScale = on ? _timeScale * _style.slow : _timeScale;
        }

        private void StartName()
        {
            float size = _style.slam > 0f ? _style.slam : 0.5f;
            nameTyper.TextAnimator.DefaultAppearancesTags = new[] { $"size a={-size}" };
            if (_style.slam <= 0f)
                nameTyper.SkipTypewriter();
        }

        private void SlamLetter(char letter)
        {
            if (_style.slam <= 0f || char.IsWhiteSpace(letter)) return;

            Restart();
            Hit(0f, 0.5f);
            Vibration.Vibrate(60, 255);
        }

        private void SlamName()
        {
            if (_style.slam <= 0f) return;

            Restart();
            Hit(0.1f, 1f);
            _sequence.InsertCallback(0.1f, () => Feel(_style));
        }

        private void Restart()
        {
            Slow(false);
            _sequence?.Kill(true);
            _sequence = DOTween.Sequence().SetUpdate(true);
        }

        private void Hit(float at, float power)
        {
            if (_style.shake > 0f)
                _sequence.Insert(at, shakeTarget.DOShakeAnchorPos(0.5f, _style.shake * power, 30));
            if (_style.burst > 0f)
                _sequence.Insert(at, shine.rectTransform.DOPunchScale(Vector3.one * _style.burst * power, 0.6f, 5))
                    .Insert(at, shakeTarget.DOPunchScale(Vector3.one * _style.burst * power * 0.08f, 0.3f, 4));
            if (_style.flash > 0f)
                _sequence.Insert(at, flash.DOFade(_style.flash * power, 0.05f)).Insert(at + 0.05f, flash.DOFade(0f, 0.4f));
        }

        private static void Feel(Style style)
        {
            if (style.vibration is { Length: > 0 }) Vibration.VibratePattern(style.vibration);
            if (style.sound) ServiceLocator.Get<IAudioService>().PlaySfx(style.sound);
        }
    }
}
