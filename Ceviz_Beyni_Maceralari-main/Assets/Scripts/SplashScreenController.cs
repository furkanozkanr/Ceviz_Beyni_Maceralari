// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace CevizBeyni.UI
{
    /// <summary>
    /// Uygulama açılışında logoyu ve telif yazısını (© Furkan Özkan) gösterir.
    /// Akış: fade-in -> bekle -> fade-out. Bu sırada sonraki sahne arka planda
    /// yüklenir, böylece yükleme süresi splash içinde gizlenir.
    /// Boot sahnesinde GameManager ile birlikte bulunmalıdır.
    /// </summary>
    public sealed class SplashScreenController : MonoBehaviour
    {
        [Header("UI")]
        [Tooltip("Logo ve telif yazısını birlikte içeren CanvasGroup.")]
        [SerializeField] private CanvasGroup _contentGroup;
        [SerializeField] private TMP_Text _copyrightLabel;

        [Header("Metin")]
        [SerializeField] private string _copyrightText = "© 2026 Furkan Özkan\nTüm hakları saklıdır.";

        [Header("Zamanlama (saniye)")]
        [SerializeField, Min(0f)] private float _fadeInDuration = 0.8f;
        [SerializeField, Min(0f)] private float _holdDuration = 1.8f;
        [SerializeField, Min(0f)] private float _fadeOutDuration = 0.6f;

        [Header("Sonraki Sahne")]
        [SerializeField] private string _nextSceneName = "MainMenu";

        private const float SceneReadyProgress = 0.9f;

        private void Awake()
        {
            if (_contentGroup == null)
            {
                Debug.LogError("[SplashScreenController] CanvasGroup atanmadı.", this);
                enabled = false;
                return;
            }

            _contentGroup.alpha = 0f;

            if (_copyrightLabel != null)
            {
                _copyrightLabel.text = _copyrightText;
            }
        }

        private IEnumerator Start()
        {
            AsyncOperation sceneLoad = SceneManager.LoadSceneAsync(_nextSceneName);
            sceneLoad.allowSceneActivation = false;

            yield return Fade(0f, 1f, _fadeInDuration);
            yield return new WaitForSecondsRealtime(_holdDuration);
            yield return Fade(1f, 0f, _fadeOutDuration);

            // Sahne hazır olana kadar bekle (genelde zaten hazırdır).
            while (sceneLoad.progress < SceneReadyProgress)
            {
                yield return null;
            }

            sceneLoad.allowSceneActivation = true;
        }

        private IEnumerator Fade(float from, float to, float duration)
        {
            if (duration <= 0f)
            {
                _contentGroup.alpha = to;
                yield break;
            }

            float elapsed = 0f;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                _contentGroup.alpha = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
                yield return null;
            }

            _contentGroup.alpha = to;
        }
    }
}
