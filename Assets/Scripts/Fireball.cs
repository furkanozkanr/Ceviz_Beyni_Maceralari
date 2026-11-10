using UnityEngine;
using CevizBeyni.Player;

namespace CevizBeyni.Obstacles
{
    /// <summary>
    /// Oyuncuya doğru (-Z) gelen ateş topu. Kendi Update'i yoktur:
    /// FireballSpawner tek döngüde Tick çağırır (daha az Update maliyeti,
    /// duraklatma/Game Over'da kolayca dondurulabilir).
    /// Hedefin kim olduğunu bilmez; yalnızca IDamageable'a vurur.
    /// Hedef dokunulmazsa (araba formu) top içinden geçip yoluna devam eder.
    /// Prefab: Trigger Collider + kinematik Rigidbody gerekir.
    /// </summary>
    [RequireComponent(typeof(Collider), typeof(Rigidbody))]
    public sealed class Fireball : MonoBehaviour
    {
        private Transform _transform;
        private float _speed;
        private bool _hitTarget;

        private void Awake()
        {
            _transform = transform;
        }

        private void OnEnable()
        {
            _hitTarget = false;
        }

        public void Initialize(float speed)
        {
            _speed = speed;
        }

        /// <summary>
        /// Topu ilerletir. Havuza geri dönmesi gerekiyorsa true döner
        /// (hedefe hasar verdi veya oyuncunun arkasında kaldı).
        /// </summary>
        public bool Tick(float deltaTime, float despawnZ)
        {
            Vector3 position = _transform.position;
            position.z -= _speed * deltaTime;
            _transform.position = position;

            return _hitTarget || position.z < despawnZ;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (_hitTarget)
            {
                return;
            }

            // Çarpışma nadirdir; GetComponentInParent maliyeti kabul edilebilir.
            IDamageable target = other.GetComponentInParent<IDamageable>();

            if (target != null && target.TakeHit())
            {
                _hitTarget = true;
            }
        }
    }
}
