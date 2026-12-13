using UnityEngine;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script
{
    public class FishPreview : MonoBehaviour
    {
        private const float RestBetweenFlaps = 0.35f;
        private const float FlapEntranceDelay = 0.12f;

        [SerializeField] private Camera previewCamera;
        [SerializeField] private Transform pivot;
        [SerializeField] private float fitSize = 2f;
        [SerializeField] private float spinSpeed;

        private GameObject _fish;
        private FishCatchMotion _motion;
        private float _motionStart;

        private void Awake() => previewCamera.enabled = false;

        public void Show(FishDataSO data, float viewportAspect) => Show(data, viewportAspect, false);

        public void Show(FishDataSO data, float viewportAspect, bool forCatch)
        {
            Clear();
            previewCamera.aspect = Mathf.Max(0.1f, viewportAspect);
            pivot.localRotation = Quaternion.identity;
            _fish = Instantiate(forCatch && data.catchPrefab ? data.catchPrefab : data.prefab, pivot);
            Quaternion stand = spinSpeed > 0f ? Quaternion.identity : Quaternion.AngleAxis(90f, Vector3.forward);
            _fish.transform.localRotation = stand * FishCatchMotion.PreviewRotation(data.shape);

            foreach (Transform t in _fish.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = pivot.gameObject.layer;

            Renderer[] renderers = _fish.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            Vector3 center = _fish.transform.InverseTransformPoint(bounds.center);
            float longestSide = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            float padding = !forCatch && data.catchPrefab ? 1f : data.previewPadding;
            float scale = FitScale(bounds.size, longestSide) * padding;
            _fish.transform.localScale *= scale;
            _fish.transform.position -= (bounds.center - pivot.position) * scale;

            bool isSprite = _fish.GetComponentInChildren<SpriteRenderer>() != null;
            foreach (Animator animator in _fish.GetComponentsInChildren<Animator>())
                animator.enabled = isSprite && spinSpeed <= 0f;

            if (spinSpeed <= 0f && !isSprite)
                _motion = new FishCatchMotion(_fish.transform, data.shape, center, longestSide * scale);
            _motionStart = Time.unscaledTime + FlapEntranceDelay;
            previewCamera.enabled = true;
        }

        private float FitScale(Vector3 size, float longestSide)
        {
            float depth = previewCamera.transform.InverseTransformPoint(pivot.position).z;
            float halfHeight = previewCamera.orthographic
                ? previewCamera.orthographicSize
                : depth * Mathf.Tan(previewCamera.fieldOfView * Mathf.Deg2Rad * .5f);

            // Leave room on both axes for the fish to tilt and lift during the catch.
            float tiltHeight = size.y + size.x * .24f;
            float tiltWidth = size.x + size.y * .20f;
            float halfWidth = halfHeight * previewCamera.aspect * .92f;
            float projectedWidth = previewCamera.orthographic ? tiltWidth : tiltWidth + halfWidth * size.z / depth;
            return Mathf.Min(fitSize / longestSide, halfHeight * 1.72f / tiltHeight, 2f * halfWidth / projectedWidth);
        }

        private void LateUpdate()
        {
            if (_fish != null) pivot.Rotate(0f, spinSpeed * Time.unscaledDeltaTime, 0f);

            float sinceEntrance = Time.unscaledTime - _motionStart;
            if (_motion == null || sinceEntrance < 0f) return;

            float elapsed = Mathf.Repeat(sinceEntrance, FishCatchMotion.Duration + RestBetweenFlaps);
            _motion.Apply(Mathf.Min(elapsed, FishCatchMotion.Duration));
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

            if (previewCamera) previewCamera.enabled = false;
        }
    }
}
