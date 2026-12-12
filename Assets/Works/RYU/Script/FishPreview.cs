using UnityEngine;

namespace Works.RYU.Script
{
    public class FishPreview : MonoBehaviour
    {
        private const float RestBetweenFlaps = 0.35f;
        private const float FlapEntranceDelay = 0.12f;

        [SerializeField] private Camera previewCamera;
        [SerializeField] private Transform pivot;
        [SerializeField] private float fitSize = 2f;

        private GameObject _fish;
        private FishCatchMotion _motion;
        private float _motionStart;

        private void Awake() => previewCamera.enabled = false;

        public void Show(GameObject prefab, string fishId, float viewportAspect)
        {
            Clear();
            previewCamera.aspect = Mathf.Max(0.1f, viewportAspect);
            _fish = Instantiate(prefab, pivot);
            _fish.transform.localRotation = Quaternion.AngleAxis(90f, Vector3.forward) * FishCatchMotion.PreviewRotation(fishId);

            foreach (Transform t in _fish.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = pivot.gameObject.layer;

            Renderer[] renderers = _fish.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            Vector3 center = _fish.transform.InverseTransformPoint(bounds.center);
            float longestSide = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            float scale = FitScale(bounds.size, longestSide) * PortraitPadding(fishId);
            _fish.transform.localScale *= scale;
            _fish.transform.position -= (bounds.center - pivot.position) * scale;

            foreach (Animator animator in _fish.GetComponentsInChildren<Animator>())
                animator.enabled = false;

            _motion = new FishCatchMotion(_fish.transform, fishId, center, longestSide * scale);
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

        // These rigs sweep farther sideways during the catch than their resting bounds suggest.
        private static float PortraitPadding(string fishId) => fishId switch
        {
            "barracuda" => .75f,
            "parrot_fish" => .79f,
            "leervis" or "queen_angelfish" => .86f,
            "electric_catfish" or "trigger_fish" or "vundu" => .91f,
            _ => 1f
        };

        private void LateUpdate()
        {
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
