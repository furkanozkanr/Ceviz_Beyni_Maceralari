// © 2026 Furkan Özkan. Tüm hakları saklıdır.
// Ceviz Beyni Maceraları — bkz. LICENSE

using UnityEngine;

namespace CevizBeyni.Core
{
    /// <summary>
    /// Oyuncuyu arkadan takip eden basit koşu kamerası.
    /// İleri (Z) ekseninde tam, yanlarda (X) kısmen takip eder; böylece şerit
    /// değişimlerinde kamera sarsılmaz.
    /// </summary>
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform _target;
        [SerializeField] private Vector3 _offset = new Vector3(0f, 4.5f, -7f);
        [SerializeField, Range(0f, 1f)] private float _lateralFollow = 0.5f;
        [SerializeField, Min(0f)] private float _lookAheadDistance = 6f;

        private Transform _transform;

        private void Awake()
        {
            _transform = transform;
        }

        private void LateUpdate()
        {
            if (_target == null)
            {
                return;
            }

            Vector3 targetPosition = _target.position;
            float lateralX = targetPosition.x * _lateralFollow;

            _transform.position = new Vector3(
                lateralX + _offset.x,
                _offset.y,
                targetPosition.z + _offset.z);

            _transform.LookAt(new Vector3(lateralX, 1f, targetPosition.z + _lookAheadDistance));
        }
    }
}
