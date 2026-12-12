using UnityEngine;

namespace Works.RYU.Script
{
    public class FishPreview : MonoBehaviour
    {
        [SerializeField] private Camera previewCamera;
        [SerializeField] private Transform pivot;
        [SerializeField] private float fitSize = 2f;

        private GameObject _fish;
        private FishCatchMotion _motion;
        private float _motionStart;

        private void Awake() => previewCamera.enabled = false;

        public void Show(GameObject prefab, string fishId)
        {
            Clear();
            _fish = Instantiate(prefab, pivot);
            _fish.transform.localRotation = FishCatchMotion.PreviewRotation(fishId);

            foreach (Transform t in _fish.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = pivot.gameObject.layer;

            Renderer[] renderers = _fish.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            Vector3 center = _fish.transform.InverseTransformPoint(bounds.center);
            float longestSide = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            float scale = FitScale(bounds.size, longestSide);
            _fish.transform.localScale *= scale;
            _fish.transform.position -= (bounds.center - pivot.position) * scale;

            foreach (Animator animator in _fish.GetComponentsInChildren<Animator>())
                animator.enabled = false;

            _motion = new FishCatchMotion(_fish.transform, fishId, center, longestSide * scale);
            _motionStart = Time.time;
            previewCamera.enabled = true;
        }

        private float FitScale(Vector3 size, float longestSide)
        {
            float depth = previewCamera.transform.InverseTransformPoint(pivot.position).z;
            float halfHeight = previewCamera.orthographic
                ? previewCamera.orthographicSize
                : depth * Mathf.Tan(previewCamera.fieldOfView * Mathf.Deg2Rad * .5f);

            // A fish that fills the frame at rest needs room to tilt and lift during the catch.
            float tiltHeight = size.y + size.x * .24f;
            float halfWidth = halfHeight * previewCamera.aspect * .92f;
            float projectedWidth = previewCamera.orthographic ? size.x : size.x + halfWidth * size.z / depth;
            return Mathf.Min(fitSize / longestSide, halfHeight * 1.72f / tiltHeight, 2f * halfWidth / projectedWidth);
        }

        private void LateUpdate()
        {
            if (_motion == null) return;

            float elapsed = Time.time - _motionStart;
            _motion.Apply(Mathf.Min(elapsed, FishCatchMotion.Duration));
            if (elapsed >= FishCatchMotion.Duration)
                _motion = null;
        }

        public void Clear()
        {
            _motion = null;
            if (_fish != null)
            {
                _fish.SetActive(false);
                Destroy(_fish);
                _fish = null;
            }

            previewCamera.enabled = false;
        }
    }
}
