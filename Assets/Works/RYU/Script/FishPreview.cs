using UnityEngine;

namespace Works.RYU.Script
{
    public class FishPreview : MonoBehaviour
    {
        private static readonly int IdleHash = Animator.StringToHash("idle");

        [SerializeField] private Camera previewCamera;
        [SerializeField] private Transform pivot;
        [SerializeField] private float fitSize = 2f;
        [SerializeField] private float animSpeed = 2f;

        private GameObject _fish;

        private void Awake() => previewCamera.enabled = false;

        public void Show(GameObject prefab)
        {
            Clear();
            _fish = Instantiate(prefab, pivot);
            _fish.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            foreach (Transform t in _fish.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = pivot.gameObject.layer;

            Renderer[] renderers = _fish.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            float scale = fitSize / Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            _fish.transform.localScale *= scale;
            _fish.transform.position -= (bounds.center - pivot.position) * scale;

            foreach (Animator animator in _fish.GetComponentsInChildren<Animator>())
            {
                animator.speed = animSpeed;
                if (animator.HasState(0, IdleHash))
                    animator.Play(IdleHash);
            }

            previewCamera.enabled = true;
        }

        public void Clear()
        {
            if (_fish != null) Destroy(_fish);
            previewCamera.enabled = false;
        }
    }
}
