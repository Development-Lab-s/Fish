using UnityEngine;
using Works.BK._00_Script;
using Works.BK._00_Script.SO;

namespace Works.RYU.Script.UI
{
    public class AquariumFish : MonoBehaviour
    {
        private static readonly Vector3 Area = new(5f, 1.1f, 0.5f);

        public FishDataSO Data { get; private set; }
        public CaughtFish Fish { get; private set; }

        private Vector3 _target;
        private float _speed;

        public void Set(FishDataSO data, CaughtFish fish)
        {
            Data = data;
            Fish = fish;
            GameObject model = Instantiate(data.prefab, transform);
            foreach (Transform t in model.GetComponentsInChildren<Transform>(true))
                t.gameObject.layer = gameObject.layer;

            Renderer[] renderers = model.GetComponentsInChildren<Renderer>();
            Bounds bounds = renderers[0].bounds;
            foreach (Renderer r in renderers)
                bounds.Encapsulate(r.bounds);

            float length = Mathf.Lerp(0.8f, 1.5f, Mathf.InverseLerp(data.minSize, data.maxSize, fish.size));
            model.transform.localScale *= length / Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);

            _speed = Random.Range(0.4f, 0.7f);
            transform.localPosition = new Vector3(Random.Range(-Area.x, Area.x), Random.Range(-Area.y, Area.y), 0f);
            _target = NextTarget();
            transform.localRotation = Quaternion.LookRotation(_target - transform.localPosition);
        }

        private Vector3 NextTarget()
        {
            Vector3 pos = transform.localPosition;
            float x = -Mathf.Sign(pos.x) * Random.Range(0.3f, 1f) * Area.x;
            float y = Mathf.Clamp(pos.y + Random.Range(-0.8f, 0.8f), -Area.y, Area.y);
            return new Vector3(x, y, Random.Range(-Area.z, Area.z));
        }

        private void Update()
        {
            Vector3 direction = _target - transform.localPosition;
            if (direction.magnitude < 0.3f)
            {
                _target = NextTarget();
                return;
            }

            transform.localRotation = Quaternion.Slerp(transform.localRotation, Quaternion.LookRotation(direction), 2f * Time.deltaTime);
            transform.localPosition += transform.localRotation * Vector3.forward * (_speed * Time.deltaTime);
        }
    }
}
