using UnityEngine;
using CevizBeyni.Core;
using CevizBeyni.Pooling;

namespace CevizBeyni.Obstacles
{
    /// <summary>
    /// Ateş toplarını oyuncunun ilerisinde, rastgele şeritlerde doğurur.
    /// Nesne havuzu kullanır: çalışma anında Instantiate/Destroy yoktur.
    /// Sadece GameState.Playing iken doğurur ve ilerletir.
    /// </summary>
    public sealed class FireballSpawner : MonoBehaviour
    {
        private const int LaneCount = 3;
        private const int CenterLane = 1;

        // Ateş topu oyuncuya bakar (-Z yönüne ilerler).
        private static readonly Quaternion FacingPlayer = Quaternion.Euler(0f, 180f, 0f);

        [Header("Referanslar")]
        [SerializeField] private Fireball _fireballPrefab;
        [SerializeField] private Transform _player;

        [Header("Havuz")]
        [SerializeField, Min(1)] private int _initialPoolSize = 12;
        [SerializeField, Min(1)] private int _maxPoolSize = 24;

        [Header("Şeritler (PlayerController ile aynı olmalı)")]
        [SerializeField, Min(0.1f)] private float _laneWidth = 2.5f;
        [SerializeField] private float _spawnHeight = 0.65f;

        [Header("Doğma")]
        [SerializeField, Min(1f)] private float _spawnDistanceAhead = 60f;
        [SerializeField, Min(0.05f)] private float _minSpawnInterval = 0.8f;
        [SerializeField, Min(0.05f)] private float _maxSpawnInterval = 1.8f;

        [Header("Ateş Topu")]
        [SerializeField, Min(0f)] private float _fireballSpeed = 12f;
        [SerializeField, Min(1f)] private float _despawnBehindDistance = 10f;

        [Header("Zorluk (opsiyonel)")]
        [Tooltip("IDifficultyProvider uygulayan bileşen (örn. DifficultyController).")]
        [SerializeField] private MonoBehaviour _difficultySource;
        [Tooltip("En yüksek zorlukta doğma aralığının çarpanı (küçük = daha sık).")]
        [SerializeField, Range(0.1f, 1f)] private float _intervalScaleAtMaxDifficulty = 0.45f;
        [Tooltip("En yüksek zorlukta ateş topu hızının çarpanı.")]
        [SerializeField, Min(1f)] private float _speedScaleAtMaxDifficulty = 1.6f;

        private ObjectPooler<Fireball> _pool;
        private GameManager _gameManager;
        private IDifficultyProvider _difficulty;
        private float _spawnTimer;
        private bool _isRunning;

        private void OnValidate()
        {
            _maxPoolSize = Mathf.Max(_maxPoolSize, _initialPoolSize);
            _maxSpawnInterval = Mathf.Max(_maxSpawnInterval, _minSpawnInterval);
        }

        private void Awake()
        {
            if (_fireballPrefab == null || _player == null)
            {
                Debug.LogError("[FireballSpawner] Prefab veya Player atanmadı.", this);
                enabled = false;
                return;
            }

            _difficulty = _difficultySource as IDifficultyProvider;
            _pool = new ObjectPooler<Fireball>(_fireballPrefab, transform, _initialPoolSize, _maxPoolSize);
        }

        private void Start()
        {
            _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogWarning("[FireballSpawner] GameManager bulunamadı; spawn yapılmayacak.", this);
                return;
            }

            _gameManager.OnStateChanged += OnGameStateChanged;
            _isRunning = _gameManager.CurrentState.IsRunActive();
            ResetSpawnTimer();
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

            TickFireballs(deltaTime);
            HandleSpawning(deltaTime);
        }

        private void TickFireballs(float deltaTime)
        {
            float despawnZ = _player.position.z - _despawnBehindDistance;
            var active = _pool.ActiveItems;

            // Geriye doğru dönüyoruz: Release sırasında listeden eleman çıkması güvenli.
            for (int i = active.Count - 1; i >= 0; i--)
            {
                Fireball fireball = active[i];

                if (fireball.Tick(deltaTime, despawnZ))
                {
                    _pool.Release(fireball);
                }
            }
        }

        private void HandleSpawning(float deltaTime)
        {
            _spawnTimer -= deltaTime;

            if (_spawnTimer > 0f)
            {
                return;
            }

            SpawnFireball();
            ResetSpawnTimer();
        }

        private void SpawnFireball()
        {
            int lane = Random.Range(0, LaneCount);

            var position = new Vector3(
                (lane - CenterLane) * _laneWidth,
                _spawnHeight,
                _player.position.z + _spawnDistanceAhead);

            Fireball fireball = _pool.Get(position, FacingPlayer);

            // Havuz sınırına ulaşıldı: bu spawn atlanır, performans korunur.
            if (fireball == null)
            {
                return;
            }

            fireball.Initialize(_fireballSpeed * Mathf.Lerp(1f, _speedScaleAtMaxDifficulty, DifficultyLevel));
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            _isRunning = current.IsRunActive();

            bool newRunStarted = current.IsNewRunStart(previous);

            // Menüye dönüş veya yeni koşu: ekranı temizle. Game Over'da toplar donuk kalır.
            if (current == GameState.Menu || newRunStarted)
            {
                _pool.ReleaseAll();
                ResetSpawnTimer();
            }
        }

        private void ResetSpawnTimer()
        {
            float intervalScale = Mathf.Lerp(1f, _intervalScaleAtMaxDifficulty, DifficultyLevel);
            _spawnTimer = Random.Range(_minSpawnInterval, _maxSpawnInterval) * intervalScale;
        }

        private float DifficultyLevel => _difficulty != null ? _difficulty.Level : 0f;
    }
}
