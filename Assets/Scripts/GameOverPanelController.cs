// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using CevizBeyni.Core;
using TMPro;
using UnityEngine;

namespace CevizBeyni.UI
{
    /// <summary>
    /// Game Over paneli: skor, en yüksek skor, "Yeni Rekor" rozeti.
    /// "Yeniden Başla" butonuna Restart(), "Ana Menü" butonuna GoToMenu() bağlanır.
    /// Paneli yalnızca GameState.GameOver iken gösterir.
    /// </summary>
    public sealed class GameOverPanelController : MonoBehaviour
    {
        [SerializeField] private GameObject _panel;
        [SerializeField] private ScoreTracker _scoreTracker;
        [SerializeField] private TMP_Text _scoreLabel;
        [SerializeField] private TMP_Text _highScoreLabel;
        [SerializeField] private GameObject _newRecordBadge;

        private GameManager _gameManager;

        private void Awake()
        {
            if (_panel == null)
            {
                Debug.LogError("[GameOverPanelController] Panel atanmadı.", this);
                enabled = false;
                return;
            }

            _panel.SetActive(false);
        }

        private void Start()
        {
            _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogWarning("[GameOverPanelController] GameManager bulunamadı.", this);
                return;
            }

            _gameManager.OnStateChanged += OnGameStateChanged;
        }

        private void OnDestroy()
        {
            if (_gameManager != null)
            {
                _gameManager.OnStateChanged -= OnGameStateChanged;
            }
        }

        // UI Button -> OnClick() olaylarına bağla.
        public void Restart()
        {
            if (_gameManager != null)
            {
                _gameManager.StartGame();
            }
        }

        public void GoToMenu()
        {
            if (_gameManager != null)
            {
                _gameManager.ReturnToMenu();
            }
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            bool isGameOver = current == GameState.GameOver;

            if (isGameOver)
            {
                FillResults();
            }

            _panel.SetActive(isGameOver);
        }

        private void FillResults()
        {
            if (_scoreTracker == null)
            {
                return;
            }

            if (_scoreLabel != null)
            {
                _scoreLabel.SetText("{0} m", _scoreTracker.Score);
            }

            if (_highScoreLabel != null)
            {
                _highScoreLabel.SetText("EN İYİ {0}", _scoreTracker.HighScore);
            }

            if (_newRecordBadge != null)
            {
                _newRecordBadge.SetActive(_scoreTracker.IsNewHighScore);
            }
        }
    }
}
