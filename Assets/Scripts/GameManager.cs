using System;
using System.Collections.Generic;
using UnityEngine;

namespace CevizBeyni.Core
{
    /// <summary>
    /// Oyunun durum makinesini (Menü, Oyun İçi, Dönüşüm, Game Over) yönetir.
    /// Diğer sistemler OnStateChanged olayına abone olarak tepki verir;
    /// GameManager hiçbir UI veya oyun mantığını doğrudan bilmez.
    /// </summary>
    public sealed class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        /// <summary>(eskiDurum, yeniDurum)</summary>
        public event Action<GameState, GameState> OnStateChanged;

        [SerializeField] private GameState _initialState = GameState.Menu;

        public GameState CurrentState { get; private set; } = GameState.None;

        // Geçerli durum geçişleri: tek yerde tanımlı, kolay genişletilir.
        private static readonly Dictionary<GameState, GameState[]> AllowedTransitions =
            new Dictionary<GameState, GameState[]>
            {
                { GameState.None,           new[] { GameState.Menu } },
                { GameState.Menu,           new[] { GameState.Playing } },
                { GameState.Playing,        new[] { GameState.Transformation, GameState.GameOver, GameState.Menu } },
                { GameState.Transformation, new[] { GameState.Playing, GameState.GameOver } },
                { GameState.GameOver,       new[] { GameState.Playing, GameState.Menu } }
            };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            ChangeState(_initialState);
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>
        /// Durumu değiştirir. Geçersiz geçişler uyarı verir ve yok sayılır.
        /// </summary>
        public bool ChangeState(GameState newState)
        {
            if (newState == CurrentState)
            {
                return false;
            }

            if (!CanTransitionTo(newState))
            {
                Debug.LogWarning($"[GameManager] Geçersiz geçiş: {CurrentState} -> {newState}");
                return false;
            }

            GameState previous = CurrentState;
            CurrentState = newState;

            Debug.Log($"[GameManager] {previous} -> {newState}");
            OnStateChanged?.Invoke(previous, newState);
            return true;
        }

        public bool CanTransitionTo(GameState newState)
        {
            return AllowedTransitions.TryGetValue(CurrentState, out GameState[] allowed)
                   && Array.IndexOf(allowed, newState) >= 0;
        }

        // UI butonlarından (UnityEvent) çağrılabilen kısayollar.
        public void StartGame()         => ChangeState(GameState.Playing);
        public void BeginTransformation() => ChangeState(GameState.Transformation);
        public void EndTransformation() => ChangeState(GameState.Playing);
        public void TriggerGameOver()   => ChangeState(GameState.GameOver);
        public void ReturnToMenu()      => ChangeState(GameState.Menu);
    }
}
