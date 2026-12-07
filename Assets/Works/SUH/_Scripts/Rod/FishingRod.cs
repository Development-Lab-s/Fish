using System;
using UnityEngine;

namespace Works.SUH._Scripts.Rod
{
    public sealed class FishingRod : MonoBehaviour
    {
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

        public event Action OnLanded;
        public event Action OnReturned;

        public bool IsLineOut => lure.IsOut || _castPending;
        public Vector3 TipPosition => tip.position;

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

        public void Cast(float power)
        {
            if (IsLineOut) return;

            _castPower = Mathf.Clamp01(power);
            _castPending = true;
            _animator.Play(RodPose.Cast);
        }

        public void ReleaseLine()
        {
            if (!_castPending) return;
            _castPending = false;

            Vector3 direction = transform.TransformDirection(localCastDirection);
            direction.y = 0f;
            direction.Normalize();

            Vector3 from = tip.position;
            float distance = Mathf.Lerp(data.MinCastDistance, data.MaxCastDistance, _castPower);
            Vector3 target = from + direction * distance;
            target.y = water.position.y;
            float flightTime = Mathf.Max(data.MinFlightTime, distance * data.FlightTimePerMeter);

            lure.Launch(from, target, flightTime, water.position.y);
            line.Show(from, from, data.FlightSag);
        }

        public void Nibble()
        {
            if (!lure.IsOut || lure.IsTaut) return;
            lure.Tug(data.NibbleDepth);
            _animator.Play(RodPose.Nibble);
        }

        public void Bite()
        {
            if (!lure.IsOut || lure.IsTaut) return;
            lure.Tug(data.BiteDepth);
            _animator.Play(RodPose.Bite);
        }

        public void HookSet()
        {
            if (!lure.IsOut) return;
            lure.Hook();
            line.SetSlack(data.TautSag);
            _animator.Play(RodPose.HookSet);
        }

        public void Tension()
        {
            if (!lure.IsOut) return;
            line.SetSlack(data.TautSag);
            _animator.Play(RodPose.Tension);
        }

        public void Reel(bool on)
        {
            if (!lure.IsOut) return;
            lure.Reel(on);
            line.SetSlack(on || lure.IsTaut ? data.TautSag : data.SlackSag);
            _animator.Play(on ? RodPose.Pumping : lure.IsTaut ? RodPose.Fight : RodPose.WaitBite);
        }

        public void Yank()
        {
            if (!lure.IsOut) return;
            lure.Reel(true, true);
            line.SetSlack(data.TautSag);
            _animator.Play(RodPose.Yank);
        }

        public void Snap()
        {
            if (!lure.IsOut) return;
            lure.Hide();
            line.Hide();
            tip.localScale = Vector3.one;
            _animator.Play(RodPose.LineBreak);
        }

        private void HandleLanded()
        {
            line.SetSlack(data.SlackSag);
            OnLanded?.Invoke();
        }

        private void HandleReturned()
        {
            line.Hide();
            tip.localScale = Vector3.one;
            _animator.Play(RodPose.Idle);
            OnReturned?.Invoke();
        }
    }
}
