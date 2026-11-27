using UnityEngine;
using CevizBeyni.Core;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Ceviz Beyni'nin 3 şeritli yolda sürekli ileri (+Z) koşmasını ve
    /// şerit değişimini (Lerp ile) yönetir.
    /// Girdiyi ILaneInput üzerinden alır, durumu GameManager olayından öğrenir.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerController : MonoBehaviour
    {
        private const int LaneCount = 3;
        private const int CenterLane = 1;
        private const float SnapThreshold = 0.001f;

        [Header("Bağımlılıklar")]
        [Tooltip("ILaneInput uygulayan bir bileşen (örn. MobileLaneInput).")]
        [SerializeField] private MonoBehaviour _laneInputSource;

        [Header("Hareket")]
        [SerializeField, Min(0f)] private float _forwardSpeed = 8f;
        [SerializeField, Min(0.1f)] private float _laneWidth = 2.5f;
        [Tooltip("Yüksek değer = daha hızlı/keskin şerit geçişi.")]
        [SerializeField, Min(1f)] private float _laneChangeSharpness = 14f;
        [Tooltip("Hız çarpanının hedefe ulaşma hızı (saniyede). Yüksek = daha ani.")]
        [SerializeField, Min(0.1f)] private float _speedBlendRate = 8f;

        [Header("Zorluk (opsiyonel)")]
        [Tooltip("IDifficultyProvider uygulayan bileşen (örn. DifficultyController).")]
        [SerializeField] private MonoBehaviour _difficultySource;
        [Tooltip("En yüksek zorlukta ileri hızın çarpanı.")]
        [SerializeField, Min(1f)] private float _maxDifficultySpeedBonus = 1.5f;

        private ILaneInput _laneInput;
        private IDifficultyProvider _difficulty;
        private GameManager _gameManager;
        private Transform _transform;
        private int _currentLane = CenterLane;
        private bool _isRunning;
        private float _speedMultiplier = 1f;
        private float _targetSpeedMultiplier = 1f;

        private void Awake()
        {
            _transform = transform;
            _laneInput = _laneInputSource as ILaneInput;
            _difficulty = _difficultySource as IDifficultyProvider;

            if (_laneInput == null)
            {
                Debug.LogError("[PlayerController] ILaneInput atanmadı veya geçersiz.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_laneInput != null)
            {
                _laneInput.LaneChangeRequested += OnLaneChangeRequested;
            }
        }

        private void Start()
        {
            // GameManager.Awake sırasından bağımsız olmak için Start'ta bağlanır.
            _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogWarning("[PlayerController] GameManager bulunamadı; oyuncu durağan kalacak.", this);
                return;
            }

            _gameManager.OnStateChanged += OnGameStateChanged;
            _isRunning = _gameManager.CurrentState.IsRunActive();
        }

        private void OnDisable()
        {
            if (_laneInput != null)
            {
                _laneInput.LaneChangeRequested -= OnLaneChangeRequested;
            }
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged -= OnGameStateChanged;
            }
        }

        private void Update()
        {
            if (!_isRunning)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            Vector3 position = _transform.position;

            _speedMultiplier = Mathf.MoveTowards(_speedMultiplier, _targetSpeedMultiplier, _speedBlendRate * deltaTime);
            float difficultyBonus = _difficulty != null
                ? Mathf.Lerp(1f, _maxDifficultySpeedBonus, _difficulty.Level)
                : 1f;

            position.z += _forwardSpeed * _speedMultiplier * difficultyBonus * deltaTime;
            position.x = SmoothLaneX(position.x, GetLaneX(_currentLane), deltaTime);

            _transform.position = position;
        }

        /// <summary>
        /// İleri koşu hızı çarpanını ayarlar (örn. araba formunda 2).
        /// immediate=false ise hedef çarpana yumuşakça geçilir.
        /// </summary>
        public void SetSpeedMultiplier(float multiplier, bool immediate = false)
        {
            _targetSpeedMultiplier = Mathf.Max(0f, multiplier);

            if (immediate)
            {
                _speedMultiplier = _targetSpeedMultiplier;
            }
        }

        private void OnLaneChangeRequested(int direction)
        {
            if (!_isRunning)
            {
                return;
            }

            _currentLane = Mathf.Clamp(_currentLane + direction, 0, LaneCount - 1);
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            _isRunning = current.IsRunActive();

            // Yeni koşu başlarken şeridi sıfırla (Dönüşüm sonrası devam ederken değil).
            if (current == GameState.Playing && previous != GameState.Transformation)
            {
                _currentLane = CenterLane;
            }
        }

        private float GetLaneX(int laneIndex)
        {
            return (laneIndex - CenterLane) * _laneWidth;
        }

        /// <summary>
        /// Kare hızından bağımsız (frame-rate independent) Lerp.
        /// Hedefe yeterince yaklaşınca tam hedefe oturur.
        /// </summary>
        private float SmoothLaneX(float currentX, float targetX, float deltaTime)
        {
            float t = 1f - Mathf.Exp(-_laneChangeSharpness * deltaTime);
            float nextX = Mathf.Lerp(currentX, targetX, t);

            return Mathf.Abs(nextX - targetX) < SnapThreshold ? targetX : nextX;
        }
    }
}
