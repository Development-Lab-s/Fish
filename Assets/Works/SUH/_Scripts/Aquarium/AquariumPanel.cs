using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Works.SUH.Aquarium
{
    [RequireComponent(typeof(RawImage))]
    public sealed class AquariumPanel : MonoBehaviour, IDragHandler, IScrollHandler
    {
        [SerializeField] private GameObject aquarium;
        [SerializeField] private RectTransform indicator;

        private RawImage _view;
        private GameObject _tank;
        private Camera _camera;
        private RenderTexture _texture;
        private Bounds _glass;
        private float _interiorWidth;
        private float _pan = 1.02f;
        private float _limit;
        private float _width;

        private void OnEnable()
        {
            _view = GetComponent<RawImage>();
            // The fishing camera already excludes CatchPreview. Keep the tank outside the fish preview frustum.
            int layer = LayerMask.NameToLayer("CatchPreview");
            _tank = Instantiate(aquarium, new Vector3(0, -100, 0), Quaternion.identity);
            foreach (Transform part in _tank.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer = layer;
            _glass = _tank.transform.Find("Glass").GetComponent<Renderer>().bounds;
            // All three layers are centred on the tank. The glass extends past their edges.
            _interiorWidth = Mathf.Min(InteriorWidth("Water"), InteriorWidth("Sand"), InteriorWidth("Backdrop"));
            _camera = new GameObject("Aquarium Camera").AddComponent<Camera>();
            _camera.transform.SetParent(_tank.transform, false);
            _camera.cullingMask = 1 << layer;
            _camera.orthographic = true;
            _camera.clearFlags = CameraClearFlags.SolidColor;
            _camera.backgroundColor = new Color(.035f, .115f, .155f, 1);
            _camera.nearClipPlane = .1f;
            _camera.farClipPlane = 6f;
            _camera.allowHDR = false;
            _camera.allowMSAA = false;
            _camera.transform.rotation = Quaternion.Euler(7, 180, 0);
            Resize();
        }

        private float InteriorWidth(string part)
        {
            Bounds bounds = _tank.transform.Find(part).GetComponent<Renderer>().bounds;
            return 2f * Mathf.Min(_glass.center.x - bounds.min.x, bounds.max.x - _glass.center.x);
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_camera != null && isActiveAndEnabled) Resize();
        }

        private void Resize()
        {
            Rect rect = _view.rectTransform.rect;
            if (rect.width <= 0 || rect.height <= 0) return;
            float aspect = rect.width / rect.height;
            float pixelScale = _view.canvas != null ? _view.canvas.scaleFactor : 1f;
            float scale = Mathf.Min(pixelScale, 1600f / Mathf.Max(rect.width, rect.height));
            int w = Mathf.Max(1, Mathf.RoundToInt(rect.width * scale));
            int h = Mathf.Max(1, Mathf.RoundToInt(rect.height * scale));
            if (_texture == null || _texture.width != w || _texture.height != h)
            {
                ReleaseTarget();
                _texture = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32) { name = "Aquarium view" };
                _texture.Create();
                _camera.targetTexture = _texture;
                _view.texture = _texture;
            }

            _camera.aspect = aspect;
            // Fit the tilted tank vertically, without showing the empty strip above the rim.
            Vector3 extents = _glass.extents;
            Vector3 up = _camera.transform.up;
            float halfHeight = extents.y * Mathf.Abs(up.y) + extents.z * Mathf.Abs(up.z);
            _camera.orthographicSize = Mathf.Min(halfHeight, _interiorWidth / (2f * aspect));
            _width = 2f * _camera.orthographicSize * aspect;
            _limit = Mathf.Max(0, (_interiorWidth - _width) * .5f);
            Pan(0);
        }

        public void OnDrag(PointerEventData eventData)
        {
            var rect = _view.rectTransform;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position,
                    eventData.pressEventCamera, out var current) &&
                RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position - eventData.delta,
                    eventData.pressEventCamera, out var previous) && rect.rect.width > 0)
                Pan((current.x - previous.x) / rect.rect.width * _width);
        }

        public void OnScroll(PointerEventData eventData)
        {
            Vector2 scroll = eventData.scrollDelta;
            Pan((Mathf.Abs(scroll.x) > Mathf.Abs(scroll.y) ? -scroll.x : scroll.y) * _width * .12f);
        }

        private void Pan(float distance)
        {
            // Camera faces -Z, so increasing world X pans toward the driftwood on screen left.
            _pan = Mathf.Clamp(_pan + distance, -_limit, _limit);
            _camera.transform.position = _glass.center + Vector3.right * _pan - _camera.transform.forward * 3f;
            if (indicator == null) return;
            float visible = Mathf.Clamp01(_width / _interiorWidth);
            float left = Mathf.InverseLerp(_limit, -_limit, _pan) * (1 - visible);
            indicator.anchorMin = new Vector2(left, 0);
            indicator.anchorMax = new Vector2(left + visible, 1);
            indicator.parent.gameObject.SetActive(_limit > 0);
        }

        private void ReleaseTarget()
        {
            if (_texture == null) return;
            _view.texture = null;
            _camera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
            _texture = null;
        }

        private void OnDisable()
        {
            if (_camera != null) _camera.enabled = false;
            ReleaseTarget();
            if (_tank != null)
            {
                _tank.SetActive(false);
                Destroy(_tank);
            }
            _camera = null;
        }
    }
}
