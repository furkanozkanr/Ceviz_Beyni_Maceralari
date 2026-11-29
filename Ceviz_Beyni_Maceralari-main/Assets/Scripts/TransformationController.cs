using System;
using UnityEngine;
using CevizBeyni.Core;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Altın şapka gücü: Ceviz Beyni <-> Spor Araba dönüşümünü yönetir.
    /// GameManager tek doğruluk kaynağıdır: araba formu = GameState.Transformation.
    /// Bu sınıf yalnızca durum değişimine tepki verir (mesh, VFX, hız, dokunulmazlık).
    /// "Dönüş" butonunun OnClick'ine RequestTransform() bağlanır.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class TransformationController : MonoBehaviour
    {
        /// <summary>Form değiştiğinde (UI, ses, kamera efekti için).</summary>
        public event Action<PlayerForm> FormChanged;

        [Header("Bağımlılıklar")]
        [SerializeField] private PlayerController _playerController;
        [SerializeField] private PlayerDamageReceiver _damageReceiver;
        [Tooltip("ITransformInput uygulayan bileşen (örn. TransformInput). Boş bırakılabilir.")]
        [SerializeField] private MonoBehaviour _transformInputSource;

        [Header("Modeller (ikisi de prefabda hazır, biri kapalı)")]
        [SerializeField] private GameObject _walnutModel;
        [SerializeField] private GameObject _carModel;

        [Header("Efekt")]
        [SerializeField] private ParticleSystem _transformVfx;

        [Header("Ayarlar")]
        [SerializeField, Min(0.5f)] private float _carDuration = 5f;
        [SerializeField, Min(0f)] private float _cooldown = 6f;
        [SerializeField, Min(1f)] private float _carSpeedMultiplier = 2f;
        [Tooltip("Araçtan çıkınca, üst üste binen topa yakalanmamak için kısa koruma.")]
        [SerializeField, Min(0f)] private float _graceAfterRevert = 1f;

        private GameManager _gameManager;
        private ITransformInput _transformInput;

        public PlayerForm CurrentForm { get; private set; } = PlayerForm.Walnut;
        public float CarTimeRemaining { get; private set; }
        public float CooldownRemaining { get; private set; }

        /// <summary>UI için 0..1 (kalan araba süresi).</summary>
        public float CarTimeNormalized => _carDuration > 0f ? CarTimeRemaining / _carDuration : 0f;

        /// <summary>UI için 0..1 (kalan bekleme süresi; 1 = yeni başladı, 0 = hazır).</summary>
        public float CooldownNormalized => _cooldown > 0f ? CooldownRemaining / _cooldown : 0f;

        public bool CanTransform =>
            _gameManager != null
            && _gameManager.CurrentState == GameState.Playing
            && CooldownRemaining <= 0f;

        private void Awake()
        {
            if (_playerController == null || _damageReceiver == null
                || _walnutModel == null || _carModel == null)
            {
                Debug.LogError("[TransformationController] Referanslar eksik.", this);
                enabled = false;
                return;
            }

            _transformInput = _transformInputSource as ITransformInput;

            if (_transformInputSource != null && _transformInput == null)
            {
                Debug.LogWarning("[TransformationController] Atanan bileşen ITransformInput uygulamıyor.", this);
            }
        }

        private void OnEnable()
        {
            if (_transformInput != null)
            {
                _transformInput.TransformRequested += RequestTransform;
            }
        }

        private void OnDisable()
        {
            if (_transformInput != null)
            {
                _transformInput.TransformRequested -= RequestTransform;
            }
        }

        private void Start()
        {
            _gameManager = GameManager.Instance;

            if (_gameManager == null)
            {
                Debug.LogWarning("[TransformationController] GameManager bulunamadı.", this);
                return;
            }

            _gameManager.OnStateChanged += OnGameStateChanged;
            ResetToWalnut();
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
            if (_gameManager == null)
            {
                return;
            }

            float deltaTime = Time.deltaTime;
            GameState state = _gameManager.CurrentState;

            if (state == GameState.Transformation)
            {
                CarTimeRemaining -= deltaTime;

                if (CarTimeRemaining <= 0f)
                {
                    _gameManager.EndTransformation();
                }
            }
            else if (state == GameState.Playing && CooldownRemaining > 0f)
            {
                CooldownRemaining = Mathf.Max(0f, CooldownRemaining - deltaTime);
            }
        }

        /// <summary>"Dönüş" butonunun OnClick olayına bağla.</summary>
        public void RequestTransform()
        {
            if (!CanTransform)
            {
                return;
            }

            _gameManager.BeginTransformation();
        }

        private void OnGameStateChanged(GameState previous, GameState current)
        {
            if (current == GameState.Transformation)
            {
                EnterCarForm();
            }
            else if (previous == GameState.Transformation)
            {
                ExitCarForm(returnedToPlay: current == GameState.Playing);
            }
            else if (current == GameState.Playing || current == GameState.Menu)
            {
                // Yeni koşu veya menüye dönüş: temiz başla.
                ResetToWalnut();
            }
        }

        private void EnterCarForm()
        {
            CurrentForm = PlayerForm.Car;
            CarTimeRemaining = _carDuration;

            SetModels(PlayerForm.Car);
            PlayVfx();

            _playerController.SetSpeedMultiplier(_carSpeedMultiplier);
            _damageReceiver.SetInvulnerable(true);

            FormChanged?.Invoke(CurrentForm);
        }

        private void ExitCarForm(bool returnedToPlay)
        {
            CurrentForm = PlayerForm.Walnut;
            CarTimeRemaining = 0f;
            CooldownRemaining = returnedToPlay ? _cooldown : 0f;

            SetModels(PlayerForm.Walnut);
            PlayVfx();

            _playerController.SetSpeedMultiplier(1f);
            _damageReceiver.SetInvulnerable(false);
            _damageReceiver.GrantGracePeriod(_graceAfterRevert);

            FormChanged?.Invoke(CurrentForm);
        }

        private void ResetToWalnut()
        {
            bool wasCar = CurrentForm == PlayerForm.Car;

            CurrentForm = PlayerForm.Walnut;
            CarTimeRemaining = 0f;
            CooldownRemaining = 0f;

            SetModels(PlayerForm.Walnut);

            _playerController.SetSpeedMultiplier(1f, immediate: true);
            _damageReceiver.SetInvulnerable(false);

            if (wasCar)
            {
                FormChanged?.Invoke(CurrentForm);
            }
        }

        private void SetModels(PlayerForm form)
        {
            _walnutModel.SetActive(form == PlayerForm.Walnut);
            _carModel.SetActive(form == PlayerForm.Car);
        }

        private void PlayVfx()
        {
            if (_transformVfx != null)
            {
                _transformVfx.Play();
            }
        }
    }
}
