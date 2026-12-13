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
        private Vector3 _nameScale;
        private Style _style;
        private Sequence _sequence;

        private void Awake()
        {
            _shineColor = shine.color;
            _nameScale = nameTyper.transform.localScale;
        }

        private void OnEnable()
        {
            fishCaughtEvent.OnEventRaised += Play;
            nameTyper.onTypewriterStart.AddListener(Slam);
        }

        private void OnDisable()
        {
            fishCaughtEvent.OnEventRaised -= Play;
            nameTyper.onTypewriterStart.RemoveListener(Slam);
            _sequence?.Kill(true);
            shine.color = _shineColor;
            shine.enabled = true;
        }

        private void Play(CatchResult result)
        {
            _style = styles[(int)result.Data.fishGrade];
            Color tint = Color.Lerp(_shineColor, config.Grade(result.Data.fishGrade).color, _style.tint);
            tint.a = _shineColor.a;
            shine.color = tint;
            shine.enabled = _style.shine;

            _sequence?.Kill(true);
            _sequence = DOTween.Sequence().SetUpdate(true);
            Hit(delay, 1f);
        }

        private void Slam()
        {
            if (_style.slam <= 0f) return;

            nameTyper.SkipTypewriter();
            _sequence?.Kill(true);
            Transform name = nameTyper.transform;
            name.localScale = _nameScale * _style.slam;
            _sequence = DOTween.Sequence().SetUpdate(true)
                .Append(name.DOScale(_nameScale, 0.16f).SetEase(Ease.InQuad))
                .Append(name.DOPunchScale(_nameScale * 0.25f, 0.35f, 8));
            Hit(0.16f, 0.8f);
        }

        private void Hit(float at, float power)
        {
            Style style = _style;
            _sequence.InsertCallback(at, () => Feel(style));
            if (style.shake > 0f)
                _sequence.Insert(at, shakeTarget.DOShakeAnchorPos(0.5f, style.shake * power, 30));
            if (style.burst > 0f)
                _sequence.Insert(at, shine.rectTransform.DOPunchScale(Vector3.one * style.burst * power, 0.6f, 5))
                    .Insert(at, shakeTarget.DOPunchScale(Vector3.one * style.burst * power * 0.08f, 0.3f, 4));
            if (style.flash > 0f)
                _sequence.Insert(at, flash.DOFade(style.flash * power, 0.05f)).Insert(at + 0.05f, flash.DOFade(0f, 0.4f));
        }

        private static void Feel(Style style)
        {
            if (style.vibration is { Length: > 0 }) Vibration.VibratePattern(style.vibration);
            if (style.sound) ServiceLocator.Get<IAudioService>().PlaySfx(style.sound);
        }
    }
}
