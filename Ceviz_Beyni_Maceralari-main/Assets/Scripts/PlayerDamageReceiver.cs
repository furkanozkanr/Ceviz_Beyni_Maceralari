using UnityEngine;
using CevizBeyni.Core;

namespace CevizBeyni.Player
{
    /// <summary>
    /// Oyuncunun hasar alma kuralını tek yerde toplar.
    /// Dokunulmazlık iki kaynaktan gelir: sürekli (araba formu) ve süreli (dönüşüm sonrası kısa koruma).
    /// Update kullanmaz; süreli koruma Time.time karşılaştırmasıyla çalışır.
    /// Collider bu objede veya bir çocuğunda olabilir.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerDamageReceiver : MonoBehaviour, IDamageable
    {
        private bool _isForcedInvulnerable;
        private float _graceUntil;

        public bool IsInvulnerable => _isForcedInvulnerable || Time.time < _graceUntil;

        public void SetInvulnerable(bool value)
        {
            _isForcedInvulnerable = value;
        }

        /// <summary>Kısa süreli ek koruma (örn. araçtan çıkarken üst üste bindiği top için).</summary>
        public void GrantGracePeriod(float seconds)
        {
            _graceUntil = Mathf.Max(_graceUntil, Time.time + seconds);
        }

        public bool TakeHit()
        {
            if (IsInvulnerable)
            {
                return false;
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }

            return true;
        }
    }
}
