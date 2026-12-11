using HardArtcore.ShoreLine;
using UnityEngine;

namespace Works.SUH._Scripts.Environment
{
    public sealed class BuoyFloat : MonoBehaviour
    {
        private const int AfterDepthCopyQueue = 2501;

        [SerializeField] private float radius = 0.8f;
        [SerializeField] private float tiltScale = 0.8f;
        [SerializeField] private float tiltSharpness = 3f;

        private WaterSurface _water;
        private Material _paint;
        private Vector3 _anchor;
        private Quaternion _heading;
        private Quaternion _tilt = Quaternion.identity;

        private void Start()
        {
            _anchor = transform.position;
            _heading = transform.rotation;
            _water = WaterSurface.Find(_anchor);
            _paint = GetComponentInChildren<MeshRenderer>().material;
            _paint.renderQueue = AfterDepthCopyQueue;
        }

        private void Update()
        {
            float center = _water.SampleHeight(_anchor);
            float east = _water.SampleHeight(_anchor + Vector3.right * radius);
            float west = _water.SampleHeight(_anchor + Vector3.left * radius);
            float north = _water.SampleHeight(_anchor + Vector3.forward * radius);
            float south = _water.SampleHeight(_anchor + Vector3.back * radius);

            float span = radius * 2f;
            float pitch = Mathf.Atan2(north - south, span) * Mathf.Rad2Deg * tiltScale;
            float roll = Mathf.Atan2(east - west, span) * Mathf.Rad2Deg * tiltScale;
            _tilt = Quaternion.Slerp(_tilt, Quaternion.Euler(-pitch, 0f, roll), 1f - Mathf.Exp(-tiltSharpness * Time.deltaTime));

            Vector3 position = _anchor;
            position.y = (center * 2f + east + west + north + south) / 6f;
            transform.SetPositionAndRotation(position, _tilt * _heading);
        }

        private void OnDestroy() => Destroy(_paint);
    }
}
