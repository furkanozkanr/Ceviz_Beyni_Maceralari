using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CevizBeyni.Pooling
{
    /// <summary>
    /// Genel amaçlı, çalışma anında bellek ayırmayan (allocation-free) nesne havuzu.
    /// - Başlangıçta önceden üretir (prewarm).
    /// - Havuz boşsa maxSize'a kadar genişler; sınırdaysa null döner (spawn atlanır).
    /// - Aktif nesneleri listede tutar: toplu güncelleme ve ReleaseAll mümkün.
    /// </summary>
    public sealed class ObjectPooler<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _container;
        private readonly int _maxSize;
        private readonly Stack<T> _inactive;
        private readonly List<T> _active;

        /// <summary>Şu an sahnede aktif olan nesneler (salt okunur).</summary>
        public IReadOnlyList<T> ActiveItems => _active;

        public int TotalCount => _inactive.Count + _active.Count;

        public ObjectPooler(T prefab, Transform container, int initialSize, int maxSize)
        {
            if (prefab == null) throw new ArgumentNullException(nameof(prefab));
            if (maxSize < 1) throw new ArgumentOutOfRangeException(nameof(maxSize));

            _prefab = prefab;
            _container = container;
            _maxSize = maxSize;
            _inactive = new Stack<T>(maxSize);
            _active = new List<T>(maxSize);

            Prewarm(Mathf.Min(initialSize, maxSize));
        }

        /// <summary>Havuzdan bir nesne alır, konumlar ve aktifleştirir. Havuz doluysa null.</summary>
        public T Get(Vector3 position, Quaternion rotation)
        {
            T item;

            if (_inactive.Count > 0)
            {
                item = _inactive.Pop();
            }
            else if (TotalCount < _maxSize)
            {
                item = CreateInstance();
            }
            else
            {
                return null;
            }

            // Önce konumla, sonra aktifleştir: eski konumda sahte trigger oluşmaz.
            item.transform.SetPositionAndRotation(position, rotation);
            item.gameObject.SetActive(true);
            _active.Add(item);
            return item;
        }

        /// <summary>Nesneyi havuza geri verir. Çift çağrı güvenlidir.</summary>
        public void Release(T item)
        {
            if (item == null || !_active.Remove(item))
            {
                return;
            }

            item.gameObject.SetActive(false);
            _inactive.Push(item);
        }

        public void ReleaseAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                Release(_active[i]);
            }
        }

        private void Prewarm(int count)
        {
            for (int i = 0; i < count; i++)
            {
                _inactive.Push(CreateInstance());
            }
        }

        private T CreateInstance()
        {
            T instance = Object.Instantiate(_prefab, _container);
            instance.gameObject.SetActive(false);
            return instance;
        }
    }
}
