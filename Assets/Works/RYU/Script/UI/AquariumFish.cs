using TMPro;
using UnityEngine;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class AquariumFish : MonoBehaviour
    {
        // Keep the swimmers between the foreground plants and the front glass.
        private static readonly Vector3 Area = new(1.62f, 0.25f, 0.045f);

        public FishDataSO Data { get; private set; }
        public CaughtFish Fish { get; private set; }

        private Vector3 _target;
        private float _speed;
        private TextMeshPro _label;
        private float _labelHeight;

        public void Set(FishDataSO data, CaughtFish fish, TextMeshPro label)
        {
            Data = data;
            Fish = fish;
            _label = label;
            _label.gameObject.SetActive(true);
            GameObject model = Instantiate(data.prefab, transform);
            foreach (Transform t in model.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = gameObject.layer;

            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            float length = Mathf.Lerp(0.24f, 0.44f, Mathf.InverseLerp(data.minSize, data.maxSize, fish.size));
            float scale = length / Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
            model.transform.localScale *= scale;
            model.transform.localPosition = (model.transform.position - bounds.center) * scale;
            _labelHeight = bounds.size.y * scale * 0.5f + 0.04f;
            if (!model.GetComponentInChildren<Collider>())
                gameObject.AddComponent<BoxCollider>().size = bounds.size * scale;

            _speed = Random.Range(0.12f, 0.21f);
            transform.localPosition = new Vector3(Random.Range(-Area.x, Area.x), Random.Range(-Area.y, Area.y), 0f);
            _target = NextTarget();
            transform.localRotation = Quaternion.LookRotation(_target - transform.localPosition);
        }

        private Vector3 NextTarget()
        {
            Vector3 pos = transform.localPosition;
            float x = -Mathf.Sign(pos.x) * Random.Range(0.3f, 1f) * Area.x;
            float y = Mathf.Clamp(pos.y + Random.Range(-0.24f, 0.24f), -Area.y, Area.y);
            return new Vector3(x, y, Random.Range(-Area.z, Area.z));
        }

        private void Update()
        {
            Vector3 direction = _target - transform.localPosition;
            if (direction.magnitude < 0.09f)
            {
                _target = NextTarget();
                return;
            }

            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(direction), 2f * Time.deltaTime);
            Vector3 next = transform.localPosition + transform.localRotation * Vector3.forward * (_speed * Time.deltaTime);
            transform.localPosition = Vector3.Min(Area, Vector3.Max(-Area, next));
            _label.transform.localPosition = transform.localPosition + Vector3.up * _labelHeight;
            _label.text = Fish.nickname;
        }
    }
}
