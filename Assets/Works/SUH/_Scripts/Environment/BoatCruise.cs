using HardArtcore.ShoreLine;
using UnityEngine;

namespace Works.SUH._Scripts.Environment
{
    public sealed class BoatCruise : MonoBehaviour
    {
        private const float BowYaw = 90f;
        private const float SampleReach = 0.8f;

        [SerializeField] private Vector2 routeRadius = new(7f, 12f);
        [SerializeField] private float cruiseSpeed = 1.3f;
        [SerializeField] private float tiltSharpness = 2f;
        [SerializeField] private float turnLean = 1.5f;

        private WaterSurface _water;
        private Material _waterMaterial;
        private Vector3 _center;
        private Vector3 _bowOffset;
        private Vector3 _beamOffset;
        private float _draft;
        private float _angle = -Mathf.PI * 0.5f;
        private Quaternion _tilt = Quaternion.identity;

        private void Start()
        {
            _center = transform.position;
            _water = WaterSurface.Find(_center);
            _waterMaterial = _water.Material;
            _draft = _center.y - _water.transform.position.y;
            MeasureHull();
        }

        private void Update()
        {
            RefreshWaves();
            float deltaTime = Time.deltaTime;

            Vector3 tangent = RouteTangent(_angle);
            _angle += cruiseSpeed * deltaTime / tangent.magnitude;

            Vector3 position = RoutePoint(_angle);
            Quaternion heading = Quaternion.LookRotation(RouteTangent(_angle)) * Quaternion.Euler(0f, BowYaw, 0f);

            float bow = SurfaceAt(position + heading * _bowOffset);
            float stern = SurfaceAt(position - heading * _bowOffset);
            float starboard = SurfaceAt(position + heading * _beamOffset);
            float port = SurfaceAt(position - heading * _beamOffset);

            float pitch = Mathf.Atan2(bow - stern, _bowOffset.magnitude * 2f) * Mathf.Rad2Deg;
            float roll = turnLean - Mathf.Atan2(starboard - port, _beamOffset.magnitude * 2f) * Mathf.Rad2Deg;
            Quaternion targetTilt = Quaternion.AngleAxis(-pitch, Vector3.forward) * Quaternion.AngleAxis(roll, Vector3.right);
            _tilt = Quaternion.Slerp(_tilt, targetTilt, 1f - Mathf.Exp(-tiltSharpness * deltaTime));

            position.y = (bow + stern + port + starboard) * 0.25f + _draft;
            transform.SetPositionAndRotation(position, heading * _tilt);
        }

        private void MeasureHull()
        {
            Quaternion rotation = transform.rotation;
            transform.rotation = Quaternion.identity;

            Bounds hull = new(transform.position, Vector3.zero);
            foreach (Renderer part in GetComponentsInChildren<Renderer>())
                hull.Encapsulate(part.bounds);

            transform.rotation = rotation;
            _bowOffset = Vector3.left * hull.extents.x * SampleReach;
            _beamOffset = Vector3.forward * hull.extents.z * SampleReach;
        }

        private void RefreshWaves()
        {
            Material current = _water.Material;
            if (current == _waterMaterial) return;
            _waterMaterial = current;
            _water.RefreshWaveCache();
        }

        private float SurfaceAt(Vector3 point) => _water.SampleHeight(point);

        private Vector3 RoutePoint(float angle) =>
            _center + new Vector3(Mathf.Cos(angle) * routeRadius.x, 0f, Mathf.Sin(angle) * routeRadius.y);

        private Vector3 RouteTangent(float angle) =>
            new(-Mathf.Sin(angle) * routeRadius.x, 0f, Mathf.Cos(angle) * routeRadius.y);
    }
}
