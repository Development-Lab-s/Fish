using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Works.SUH._Scripts.Aquarium
{
    [RequireComponent(typeof(RawImage))]
    public sealed class AquariumPanel : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IScrollHandler
    {
        private const string TankLayer = "CatchPreview";
        private const float MaxTexturePixels = 1600f;
        private const float CameraDistance = 3f;
        private const float ScrollStep = 0.12f;

        private static readonly Vector3 TankPosition = new(0f, -100f, 0f);
        private static readonly Quaternion ViewAngle = Quaternion.Euler(7f, 180f, 0f);

        [SerializeField] private GameObject aquarium;
        [SerializeField] private RectTransform indicator;
        [SerializeField] private Transform tankOrigin;

        private RawImage _view;
        private GameObject _tank;
        private Camera _camera;
        private RenderTexture _texture;
        private Bounds _glass;
        private float _interiorWidth;
        private float _pan = 1.02f;
        private float _targetPan;
        private float _velocity;
        private float _dragSpeed;
        private float _lastDragTime;
        private bool _dragging;
        private float _limit;
        private float _width;

        private void OnEnable()
        {
            _view = GetComponent<RawImage>();
            int layer = LayerMask.NameToLayer(TankLayer);
            _tank = Instantiate(aquarium, tankOrigin ? tankOrigin.position : TankPosition, Quaternion.identity, tankOrigin);
            foreach (Transform part in _tank.GetComponentsInChildren<Transform>(true))
                part.gameObject.layer = layer;

            _glass = PartBounds("Glass");
            _interiorWidth = Mathf.Min(InteriorWidth("Water"), InteriorWidth("Sand"));
            // Let the world behind the UI show through the water and glass.
            _tank.transform.Find("Backdrop").GetComponent<Renderer>().enabled = false;
            _camera = CreateCamera(layer);
            _dragging = false;
            _targetPan = _pan;
            _velocity = 0f;
            Resize();
        }

        private void OnRectTransformDimensionsChange()
        {
            if (_camera) Resize();
        }

        private void OnDisable()
        {
            if (!_camera) return;
            _camera.enabled = false;
            ReleaseTexture();
            _tank.SetActive(false);
            Destroy(_tank);
            _camera = null;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            eventData.eligibleForClick = false;
            _dragging = true;
            _targetPan = _pan;
            _velocity = _dragSpeed = 0f;
            _lastDragTime = Time.unscaledTime;
        }

        public void OnDrag(PointerEventData eventData)
        {
            RectTransform rect = _view.rectTransform;
            if (rect.rect.width <= 0f) return;
            Camera eventCamera = eventData.pressEventCamera;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position, eventCamera, out Vector2 current)) return;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position - eventData.delta, eventCamera, out Vector2 previous)) return;

            float distance = (current.x - previous.x) / rect.rect.width * _width;
            float dt = Mathf.Max(0.001f, Mathf.Max(Time.unscaledDeltaTime, Time.unscaledTime - _lastDragTime));
            _dragSpeed = Mathf.Lerp(_dragSpeed, distance / dt, 1f - Mathf.Exp(-25f * dt));
            _lastDragTime = Time.unscaledTime;
            Pan(distance);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _dragging = false;
            // Holding still before lifting the finger cancels the flick.
            if (Time.unscaledTime - _lastDragTime < 0.09f)
                Pan(Mathf.Clamp(_dragSpeed * 0.14f, -_width * 0.65f, _width * 0.65f));
        }

        public void OnScroll(PointerEventData eventData)
        {
            Vector2 scroll = eventData.scrollDelta;
            float amount = Mathf.Abs(scroll.x) > Mathf.Abs(scroll.y) ? -scroll.x : scroll.y;
            Pan(amount * _width * ScrollStep);
        }

        public bool TryRaycast(PointerEventData eventData, out RaycastHit hit)
        {
            hit = default;
            if (!_camera || eventData.dragging) return false;
            RectTransform rect = _view.rectTransform;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, eventData.position,
                    eventData.pressEventCamera, out Vector2 local) || !rect.rect.Contains(local)) return false;
            Ray ray = _camera.ViewportPointToRay(Rect.PointToNormalized(rect.rect, local));
            return Physics.Raycast(ray, out hit, _camera.farClipPlane, _camera.cullingMask);
        }

        private Bounds PartBounds(string part) => _tank.transform.Find(part).GetComponent<Renderer>().bounds;

        private float InteriorWidth(string part)
        {
            Bounds bounds = PartBounds(part);
            return 2f * Mathf.Min(_glass.center.x - bounds.min.x, bounds.max.x - _glass.center.x);
        }

        private Camera CreateCamera(int layer)
        {
            var tankCamera = new GameObject("Aquarium Camera").AddComponent<Camera>();
            tankCamera.transform.SetParent(_tank.transform, false);
            tankCamera.transform.rotation = ViewAngle;
            tankCamera.cullingMask = 1 << layer;
            tankCamera.orthographic = true;
            tankCamera.clearFlags = CameraClearFlags.SolidColor;
            tankCamera.backgroundColor = Color.clear;
            tankCamera.nearClipPlane = 0.1f;
            tankCamera.farClipPlane = 6f;
            tankCamera.allowHDR = false;
            tankCamera.allowMSAA = false;
            return tankCamera;
        }

        private void Resize()
        {
            Rect rect = _view.rectTransform.rect;
            if (rect.width <= 0f || rect.height <= 0f) return;

            float aspect = rect.width / rect.height;
            float scale = Mathf.Min(_view.canvas.scaleFactor, MaxTexturePixels / Mathf.Max(rect.width, rect.height));
            int width = Mathf.Max(1, Mathf.RoundToInt(rect.width * scale));
            int height = Mathf.Max(1, Mathf.RoundToInt(rect.height * scale));
            if (!_texture || _texture.width != width || _texture.height != height)
                CreateTexture(width, height);

            Vector3 extents = _glass.extents;
            Vector3 up = _camera.transform.up;
            float halfHeight = extents.y * Mathf.Abs(up.y) + extents.z * Mathf.Abs(up.z);

            _camera.aspect = aspect;
            _camera.orthographicSize = Mathf.Min(halfHeight, _interiorWidth / (2f * aspect));
            _width = 2f * _camera.orthographicSize * aspect;
            _limit = Mathf.Max(0f, (_interiorWidth - _width) * 0.5f);
            _pan = Mathf.Clamp(_pan, -_limit, _limit);
            Pan(0f);
            UpdateView();
        }

        private void CreateTexture(int width, int height)
        {
            ReleaseTexture();
            _texture = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = "Aquarium view" };
            _texture.Create();
            _camera.targetTexture = _texture;
            _view.texture = _texture;
        }

        private void Pan(float distance)
        {
            _targetPan = Mathf.Clamp(_targetPan + distance, -_limit, _limit);
        }

        private void LateUpdate()
        {
            if (_pan == _targetPan || Time.unscaledDeltaTime <= 0f) return;
            // Don't skip the slide when the first frame stalls loading the tank.
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _pan = Mathf.SmoothDamp(_pan, _targetPan, ref _velocity, _dragging ? 0.045f : 0.19f,
                Mathf.Infinity, dt);
            _pan = Mathf.Clamp(_pan, -_limit, _limit);
            if (Mathf.Abs(_pan - _targetPan) < 0.0001f)
            {
                _pan = _targetPan;
                _velocity = 0f;
            }
            UpdateView();
        }

        private void UpdateView()
        {
            _camera.transform.position = _glass.center + Vector3.right * _pan - _camera.transform.forward * CameraDistance;

            float visible = Mathf.Clamp01(_width / _interiorWidth);
            float left = Mathf.InverseLerp(_limit, -_limit, _pan) * (1f - visible);
            indicator.anchorMin = new Vector2(left, 0f);
            indicator.anchorMax = new Vector2(left + visible, 1f);
            indicator.parent.gameObject.SetActive(_limit > 0f);
        }

        private void ReleaseTexture()
        {
            if (!_texture) return;

            _view.texture = null;
            _camera.targetTexture = null;
            _texture.Release();
            Destroy(_texture);
            _texture = null;
        }
    }
}
