// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using CevizBeyni.Core;
using TMPro;
using UnityEngine;

namespace CevizBeyni.UI
{
    /// <summary>
    /// Oyun içi skor ve en yüksek skor yazısı. ScoreTracker olayını dinler.
    /// SetText(format, int) kullanır: string allocation yok.
    /// </summary>
    public sealed class ScoreHudController : MonoBehaviour
    {
        [SerializeField] private ScoreTracker _tracker;
        [SerializeField] private TMP_Text _scoreLabel;
        [SerializeField] private TMP_Text _highScoreLabel;

        private void Awake()
        {
            if (_tracker == null)
            {
                Debug.LogError("[ScoreHudController] ScoreTracker atanmadı.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _tracker.ScoreChanged += OnScoreChanged;
            Refresh();
        }

        private void OnDisable()
        {
            _tracker.ScoreChanged -= OnScoreChanged;
        }

        private void OnScoreChanged(int _) => Refresh();

        private void Refresh()
        {
            if (_scoreLabel != null)
            {
                _scoreLabel.SetText("{0} m", _tracker.Score);
            }

            if (_highScoreLabel != null)
            {
                _highScoreLabel.SetText("EN İYİ {0}", _tracker.HighScore);
            }
        }
    }
}
