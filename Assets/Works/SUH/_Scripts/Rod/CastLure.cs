using System;
using UnityEngine;
using Works.SUH._Scripts.Rod.Data;

namespace Works.SUH._Scripts.Rod
{
    public sealed class CastLure : MonoBehaviour
    {
        private const float ReturnDistanceSqr = 0.09f;

        private enum Phase { Hidden, Flying, Floating, Hooked, Reeling }

        [SerializeField] private CastLineSO data;

        private Phase _phase;
        private Vector3 _launchPoint;
        private Vector3 _launchVelocity;
        private Vector3 _anchor;
        private float _elapsed;
        private float _flightTime;
        private float _waterY;
        private float _tug;
        private float _reelSpeed;
        private float _swimSeed;
        private bool _hooked;

        public event Action OnLanded;
        public event Action OnReturned;

        public bool IsOut => _phase != Phase.Hidden;
        public bool IsTaut => _phase == Phase.Hooked || _phase == Phase.Reeling;
        public Vector3 Eye => transform.position;

        public void Launch(Vector3 from, Vector3 target, float flightTime, float waterY)
        {
            _launchPoint = from;
            _flightTime = flightTime;
            _waterY = waterY;
            _elapsed = 0f;
            _tug = 0f;
            _hooked = false;

            Vector3 delta = target - from;
            _launchVelocity = delta / flightTime;
            _launchVelocity.y = (delta.y + 0.5f * data.gravity * flightTime * flightTime) / flightTime;

            transform.position = from;
            _phase = Phase.Flying;
            gameObject.SetActive(true);
        }

        public bool TryTug(float depth)
        {
            if (_phase != Phase.Floating) return false;

            _tug = Mathf.Max(_tug, depth);
            return true;
        }

        public bool TryHook()
        {
            if (_phase != Phase.Floating) return false;

            _hooked = true;
            _swimSeed = UnityEngine.Random.value * 100f;
            _anchor = transform.position - SwimOffset();
            _phase = Phase.Hooked;
            return true;
        }

        public bool TryReel(bool on, bool yank = false)
        {
            if (on)
            {
                if (_phase == Phase.Hidden || _phase == Phase.Flying) return false;

                _reelSpeed = yank ? data.yankSpeed : data.reelSpeed;
                _phase = Phase.Reeling;
                return true;
            }

            if (_phase != Phase.Reeling) return false;

            _anchor = transform.position - (_hooked ? SwimOffset() : Vector3.zero);
            _phase = _hooked ? Phase.Hooked : Phase.Floating;
            return true;
        }

        public void Hide()
        {
            _phase = Phase.Hidden;
            gameObject.SetActive(false);
        }

        public void Tick(float deltaTime, Vector3 tip)
        {
            _tug = Mathf.Lerp(_tug, 0f, 1f - Mathf.Exp(-data.tugRecovery * deltaTime));

            switch (_phase)
            {
                case Phase.Flying: TickFlight(deltaTime); break;
                case Phase.Floating: TickFloat(); break;
                case Phase.Hooked: TickHooked(); break;
                case Phase.Reeling: TickReel(deltaTime, tip); break;
                default: return;
            }

            Vector3 toTip = tip - transform.position;
            if (toTip.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.FromToRotation(Vector3.up, toTip);
        }

        private void TickFlight(float deltaTime)
        {
            _elapsed += deltaTime;
            if (_elapsed < _flightTime)
            {
                transform.position = _launchPoint + _launchVelocity * _elapsed
                                     + 0.5f * data.gravity * _elapsed * _elapsed * Vector3.down;
                return;
            }

            _anchor = _launchPoint + _launchVelocity * _flightTime;
            _anchor.y = _waterY;
            _phase = Phase.Floating;
            TickFloat();
            OnLanded?.Invoke();
        }

        private void TickFloat()
        {
            float bob = Mathf.Sin(Time.time * data.bobFrequency * Mathf.PI * 2f) * data.bobAmplitude;
            transform.position = new Vector3(_anchor.x, _waterY + bob - _tug, _anchor.z);
        }

        private void TickHooked()
        {
            Vector3 position = _anchor + SwimOffset();
            position.y = _waterY - data.hookedDepth - _tug;
            transform.position = position;
        }

        private Vector3 SwimOffset()
        {
            float time = Time.time * data.swimSpeed + _swimSeed;
            float x = (Mathf.PerlinNoise(time, 0f) - 0.5f) * 2f * data.swimRadius;
            float z = (Mathf.PerlinNoise(0f, time) - 0.5f) * data.swimRadius;
            return new Vector3(x, 0f, z);
        }

        private void TickReel(float deltaTime, Vector3 tip)
        {
            Vector3 next = Vector3.MoveTowards(transform.position, tip, _reelSpeed * deltaTime);
            Vector2 flat = new Vector2(next.x - tip.x, next.z - tip.z);
            if (flat.sqrMagnitude > data.stowDistance * data.stowDistance)
                next.y = _hooked ? _waterY - data.hookedDepth * 0.5f : _waterY;

            transform.position = next;
            if ((next - tip).sqrMagnitude > ReturnDistanceSqr) return;

            Hide();
            OnReturned?.Invoke();
        }
    }
}
