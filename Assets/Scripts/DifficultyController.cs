// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using UnityEngine;

namespace CevizBeyni.Core
{
    /// <summary>
    /// Koşu süresine göre 0..1 arası zorluk seviyesi üretir (zorluk eğrisi).
    /// Sayaç yalnızca koşu aktifken ilerler; yeni koşuda veya menüde sıfırlanır.
    /// </summary>
    public sealed class DifficultyController : MonoBehaviour, IDifficultyProvider
    {
        [Tooltip("Zorluğun 0'dan 1'e çıkması için gereken koşu süresi (saniye).")]
        [SerializeField, Min(1f)] private float _rampDuration = 90f;

        [Tooltip("X: ilerleme (0..1), Y: zorluk (0..1).")]
        [SerializeField] private AnimationCurve _curve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private GameManager _gameManager;
        private float _elapsed;
        private bool _isRunning;

        public float Level { get; private set; }

        private void Start()
        {
            _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogWarning("[DifficultyController] GameManager bulunamadı; zorluk sabit kalacak.", this);
                return;
            }

            _gameManager.OnStateChanged += OnGameStateChanged;
            _isRunning = _gameManager.CurrentState.IsRunActive();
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

            _elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(_elapsed / _rampDuration);
            Level = Mathf.Clamp01(_curve.Evaluate(progress));
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            _isRunning = current.IsRunActive();

            if (current == GameState.Menu || current.IsNewRunStart(previous))
            {
                _elapsed = 0f;
                Level = 0f;
            }
        }
    }
}
