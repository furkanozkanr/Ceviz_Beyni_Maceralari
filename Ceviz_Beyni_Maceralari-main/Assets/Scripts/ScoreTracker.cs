// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using System;
using UnityEngine;

namespace CevizBeyni.Core
{
    /// <summary>
    /// Mesafeye dayalı skoru hesaplar ve en yüksek skoru PlayerPrefs'te saklar.
    /// UI'yı bilmez; ScoreChanged olayı ve özellikler üzerinden okunur.
    /// Özellikler anlık hesaplandığı için olay abonelik sırasından bağımsızdır.
    /// </summary>
    public sealed class ScoreTracker : MonoBehaviour
    {
        private const string HighScoreKey = "CevizBeyni.HighScore";

        public event Action<int> ScoreChanged;

        [SerializeField] private Transform _player;
        [SerializeField, Min(0.01f)] private float _pointsPerMeter = 1f;

        private GameManager _gameManager;
        private float _startZ;
        private bool _isRunning;
        private int _bestBeforeRun;

        public int Score { get; private set; }
        public int HighScore => Mathf.Max(_bestBeforeRun, Score);
        public bool IsNewHighScore => Score > _bestBeforeRun;

        private void Awake()
        {
            if (_player == null)
            {
                Debug.LogError("[ScoreTracker] Player atanmadı.", this);
                enabled = false;
                return;
            }

            _bestBeforeRun = PlayerPrefs.GetInt(HighScoreKey, 0);
        }

        private void Start()
        {
            _startZ = _player.position.z;
            _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogWarning("[ScoreTracker] GameManager bulunamadı; skor sayılmayacak.", this);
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

            float distance = Mathf.Max(0f, _player.position.z - _startZ);
            int score = Mathf.FloorToInt(distance * _pointsPerMeter);

            if (score != Score)
            {
                Score = score;
                ScoreChanged?.Invoke(Score);
            }
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            _isRunning = current.IsRunActive();

            if (current == GameState.GameOver || current == GameState.Menu)
            {
                SaveIfBest();
            }

            if (current == GameState.Menu || current.IsNewRunStart(previous))
            {
                StartNewRun();
            }
        }

        private void StartNewRun()
        {
            _bestBeforeRun = PlayerPrefs.GetInt(HighScoreKey, 0);
            _startZ = _player.position.z;
            Score = 0;
            ScoreChanged?.Invoke(Score);
        }

        private void SaveIfBest()
        {
            if (Score > _bestBeforeRun)
            {
                PlayerPrefs.SetInt(HighScoreKey, Score);
                PlayerPrefs.Save();
            }
        }
    }
}
