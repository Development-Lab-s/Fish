using System;
using UnityEngine;
using Works.SUH._Scripts.Rod.Data;
using Works.SUH._Scripts.Rod.Interface;

namespace Works.SUH._Scripts.Rod
{
    public sealed class FishingRod : MonoBehaviour, IFishingRod
    {
        private const float ReleasePoint = 0.4f;

        private static readonly Vector3 CollapsedScale = Vector3.one * 0.0001f;

        [SerializeField] private CastLineSO data;
        [SerializeField] private CastLure lure;
        [SerializeField] private FishingLine line;
        [SerializeField] private Transform tip;
        [SerializeField] private Transform water;
        [SerializeField] private Vector3 localCastDirection = Vector3.forward;

        private RodAnimator _animator;
        private float _castPower;
        private bool _castPending;
        private bool _charging;

        public event Action OnLanded;

        public bool IsLineOut => lure.IsOut || _castPending;
        public Vector3 TipPosition => tip.position;

        private float WindUpPoint => Mathf.Min(data.windUpTime, ReleasePoint);

        private void Awake()
        {
            _animator = new RodAnimator(GetComponent<Animator>());
            line.SetFloor(water.position.y);
        }

        private void OnEnable()
        {
            lure.OnLanded += HandleLanded;
            lure.OnReturned += HandleReturned;
        }

        private void OnDisable()
        {
            lure.OnLanded -= HandleLanded;
            lure.OnReturned -= HandleReturned;
        }

        private void LateUpdate()
        {
            if (!lure.IsOut) return;

            tip.localScale = CollapsedScale;
            float deltaTime = Time.deltaTime;
            Vector3 tipPosition = tip.position;
            lure.Tick(deltaTime, tipPosition);

            if (lure.IsOut)
                line.Draw(tipPosition, lure.Eye, deltaTime);
        }

        public void Charge(float power)
        {
            if (IsLineOut) return;

            _castPower = Mathf.Clamp01(power);
            _charging = true;

            float windUp = 1f - (1f - _castPower) * (1f - _castPower);
            float shake = _castPower >= 1f ? Mathf.Sin(Time.time * data.chargeShakeFrequency) * data.chargeShake : 0f;
            _animator.Hold(RodPose.Cast, windUp * WindUpPoint + shake);
        }

        public void Cast(float power)
        {
            if (_castPending) return;
            if (lure.IsOut) Stow();

            _castPower = Mathf.Clamp01(power);
            _castPending = true;

            if (_charging) _animator.Resume();
            else _animator.PlayFrom(RodPose.Cast, WindUpPoint);
            _charging = false;
        }

        public void ReleaseLine()
        {
            if (!_castPending) return;
            _castPending = false;

            Vector3 direction = transform.TransformDirection(localCastDirection);
            direction.y = 0f;
            direction.Normalize();

            Vector3 from = tip.position;
            float distance = Mathf.Lerp(data.minCastDistance, data.maxCastDistance, _castPower);
            Vector3 target = from + direction * distance;
            target.y = water.position.y;
            float flightTime = Mathf.Max(data.minFlightTime, distance * data.flightTimePerMeter);

            lure.Launch(from, target, flightTime, water.position.y);
            line.Show(from, from, data.flightSag);
        }

        public void Nibble()
        {
            if (!lure.TryTug(data.nibbleDepth)) return;
            _animator.Play(RodPose.Nibble);
        }

        public void Bite()
        {
            if (!lure.TryTug(data.biteDepth)) return;
            _animator.Play(RodPose.Bite);
        }

        public void HookSet()
        {
            if (!lure.TryHook()) return;
            line.SetSlack(data.tautSag);
            _animator.Play(RodPose.HookSet);
        }

        public void Tension()
        {
            if (!lure.IsOut) return;
            line.SetSlack(data.tautSag);
            _animator.Play(RodPose.Tension);
        }

        public void Reel(bool on)
        {
            if (!lure.TryReel(on)) return;
            line.SetSlack(on || lure.IsTaut ? data.tautSag : data.slackSag);
            _animator.Play(on ? RodPose.Pumping : lure.IsTaut ? RodPose.Fight : RodPose.WaitBite);
        }

        public void Yank()
        {
            if (!lure.TryReel(true, true)) return;
            line.SetSlack(data.tautSag);
            _animator.Play(RodPose.Yank);
        }

        public void Snap()
        {
            if (!lure.IsOut) return;
            Stow();
            _animator.Play(RodPose.LineBreak);
        }

        private void HandleLanded()
        {
            line.SetSlack(data.slackSag);
            OnLanded?.Invoke();
        }

        private void HandleReturned()
        {
            line.Hide();
            tip.localScale = Vector3.one;
            _animator.Play(RodPose.Idle);
        }

        private void Stow()
        {
            lure.Hide();
            line.Hide();
            tip.localScale = Vector3.one;
        }
    }
}
