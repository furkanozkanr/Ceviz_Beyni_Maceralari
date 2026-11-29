// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using CevizBeyni.Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CevizBeyni.UI
{
    /// <summary>
    /// "Dönüş" butonu, bekleme göstergesi ve araba süre barı.
    /// TransformationController'ın özelliklerini okur; oyun mantığını değiştirmez.
    /// Image bileşenleri Image Type = Filled olmalıdır.
    /// Metin yalnızca değiştiğinde güncellenir (Update içinde allocation yok).
    /// </summary>
    public sealed class TransformHudController : MonoBehaviour
    {
        private const string ReadyText = "DÖNÜŞ HAZIR";

        [SerializeField] private TransformationController _transformation;

        [Header("UI")]
        [SerializeField] private Button _transformButton;
        [Tooltip("Bekleme sırasında butonun üstünde dolan/boşalan örtü (1 = yeni başladı).")]
        [SerializeField] private Image _cooldownFill;
        [Tooltip("Araba formunda kalan süreyi gösteren bar.")]
        [SerializeField] private Image _carTimeFill;
        [SerializeField] private GameObject _carTimeBarRoot;
        [SerializeField] private TMP_Text _statusLabel;

        private bool _lastInteractable;
        private bool _lastBarVisible;
        private int _lastLabelKey = -1;

        private void Awake()
        {
            if (_transformation == null)
            {
                Debug.LogError("[TransformHudController] TransformationController atanmadı.", this);
                enabled = false;
            }
        }

        private void Start()
        {
            _lastInteractable = !_transformation.CanTransform; // ilk karede zorla güncelle
            _lastBarVisible = _carTimeBarRoot != null && !_carTimeBarRoot.activeSelf;
        }

        private void Update()
        {
            bool isCar = _transformation.CurrentForm == PlayerForm.Car;

            UpdateFills(isCar);
            UpdateButton();
            UpdateBar(isCar);
            UpdateLabel(isCar);
        }

        private void UpdateFills(bool isCar)
        {
            if (_cooldownFill != null)
            {
                _cooldownFill.fillAmount = _transformation.CooldownNormalized;
            }

            if (_carTimeFill != null)
            {
                _carTimeFill.fillAmount = isCar ? _transformation.CarTimeNormalized : 0f;
            }
        }

        private void UpdateButton()
        {
            if (_transformButton == null)
            {
                return;
            }

            bool canTransform = _transformation.CanTransform;

            if (canTransform != _lastInteractable)
            {
                _lastInteractable = canTransform;
                _transformButton.interactable = canTransform;
            }
        }

        private void UpdateBar(bool isCar)
        {
            if (_carTimeBarRoot == null || isCar == _lastBarVisible)
            {
                return;
            }

            _lastBarVisible = isCar;
            _carTimeBarRoot.SetActive(isCar);
        }

        private void UpdateLabel(bool isCar)
        {
            if (_statusLabel == null)
            {
                return;
            }

            // key: 0 = hazır, 1xxx = bekleme (sn), 2xxx = araba (sn)
            int key;
            int seconds = 0;

            if (isCar)
            {
                seconds = Mathf.CeilToInt(_transformation.CarTimeRemaining);
                key = 2000 + seconds;
            }
            else if (_transformation.CooldownRemaining > 0f)
            {
                seconds = Mathf.CeilToInt(_transformation.CooldownRemaining);
                key = 1000 + seconds;
            }
            else
            {
                key = 0;
            }

            if (key == _lastLabelKey)
            {
                return;
            }

            _lastLabelKey = key;

            if (key == 0)
            {
                _statusLabel.SetText(ReadyText);
            }
            else if (key >= 2000)
            {
                _statusLabel.SetText("ARABA {0} sn", seconds);
            }
            else
            {
                _statusLabel.SetText("BEKLE {0} sn", seconds);
            }
        }
    }
}
