using UnityEngine;
using CevizBeyni.Core;

namespace CevizBeyni.Obstacles
{
    /// <summary>
    /// Oyuncuya doğru (-Z) gelen ateş topu. Kendi Update'i yoktur:
    /// FireballSpawner tek döngüde Tick çağırır (daha az Update maliyeti,
    /// duraklatma/Game Over'da kolayca dondurulabilir).
    /// Prefab: Trigger Collider + kinematik Rigidbody gerekir.
    /// </summary>
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class Fireball : MonoBehaviour
    {
        private const string PlayerTag = "Player";

        private Transform _transform;
        private float _speed;
        private bool _hitPlayer;

        private void Awake()
        {
            _transform = transform;
        }

        private void OnEnable()
        {
            _hitPlayer = false;
        }

        public void Initialize(float speed)
        {
            _speed = speed;
        }

        /// <summary>
        /// Topu ilerletir. Havuza geri dönmesi gerekiyorsa true döner
        /// (oyuncuya çarptı veya oyuncunun arkasında kaldı).
        /// </summary>
        public bool Tick(float deltaTime, float despawnZ)
        {
            Vector3 position = _transform.position;
            position.z -= _speed * deltaTime;
            _transform.position = position;

            return _hitPlayer || position.z < despawnZ;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hitPlayer || !other.CompareTag(PlayerTag))
            {
                return;
            }

            _hitPlayer = true;

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerGameOver();
            }
        }
    }
}
