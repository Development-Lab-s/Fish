using UnityEngine;

namespace Works.SUH._Scripts.Environment
{
    public sealed class BeamSweep : MonoBehaviour
    {
        [SerializeField] private float degreesPerSecond = 30f;
        [SerializeField] private Transform flash;
        [SerializeField] private float flashGain = 2.5f;
        [SerializeField] private float flashSharpness = 12f;

        private Transform _camera;
        private Vector3 _flashScale;

        private void Start()
        {
            _camera = Camera.main.transform;
            _flashScale = flash.localScale;
        }

        private void Update()
        {
            transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f, Space.Self);
            Vector3 toCamera = (_camera.position - transform.position).normalized;
            float facing = Mathf.Abs(Vector3.Dot(transform.forward, toCamera));
            flash.localScale = _flashScale * (1f + flashGain * Mathf.Pow(facing, flashSharpness));
        }
    }
}
