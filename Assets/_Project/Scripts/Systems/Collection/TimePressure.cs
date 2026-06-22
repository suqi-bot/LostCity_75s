using UnityEngine;
using Last90.Core;

namespace Last90.Systems.Collection
{
    public class TimePressure : MonoBehaviour
    {
        [SerializeField] private Camera _mainCamera;
        [SerializeField] private float _shakeIntensity = 0.1f;
        [SerializeField] private float _shakeDuration = 0.5f;
        [SerializeField] private Color _warningColor = new Color(1f, 0.9f, 0.5f, 0.3f);
        [SerializeField] private Color _dangerColor = new Color(1f, 0.3f, 0.3f, 0.5f);

        private SpriteRenderer _overlayRenderer;
        private int _currentPhase = 0;

        private void Start()
        {
            if (_mainCamera == null) _mainCamera = Camera.main;
            CreateOverlay();
        }

        private void OnEnable()
        {
            if (TimeManager.Instance != null)
                TimeManager.Instance.OnPhaseChanged += OnPhaseChanged;
        }

        private void OnDisable()
        {
            if (TimeManager.Instance != null)
                TimeManager.Instance.OnPhaseChanged -= OnPhaseChanged;
        }

        private void CreateOverlay()
        {
            var overlayObj = new GameObject("ScreenOverlay");
            overlayObj.transform.SetParent(_mainCamera.transform);
            overlayObj.transform.localPosition = new Vector3(0, 0, 10);

            _overlayRenderer = overlayObj.AddComponent<SpriteRenderer>();
            _overlayRenderer.sortingOrder = 100;
            _overlayRenderer.color = Color.clear;
        }

        private void OnPhaseChanged(int phase)
        {
            _currentPhase = phase;
            UpdateVisuals();
        }

        private void Update()
        {
            if (_currentPhase == 2)
            {
                // Screen shake effect in danger phase
                float shakeX = Random.Range(-_shakeIntensity, _shakeIntensity);
                float shakeY = Random.Range(-_shakeIntensity, _shakeIntensity);
                _mainCamera.transform.localPosition = new Vector3(shakeX, shakeY, -10);
            }
        }

        private void UpdateVisuals()
        {
            if (_overlayRenderer == null) return;

            switch (_currentPhase)
            {
                case 0:
                    _overlayRenderer.color = Color.clear;
                    break;
                case 1:
                    _overlayRenderer.color = _warningColor;
                    break;
                case 2:
                    _overlayRenderer.color = _dangerColor;
                    break;
            }
        }
    }
}