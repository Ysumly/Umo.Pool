// Author: Umo <3356455519@qq.com>

using System.Collections.Generic;
using UnityEngine;

namespace Umo.Pool
{
    /// <summary>
    /// 组件对象池 — 适用于 MonoBehaviour 组件的复用。
    /// 实现 IPool&lt;T&gt; 统一接口，自动 SetActive 管理和 IPoolable 回调。
    ///
    /// 使用方式：
    /// <code>
    ///   var pool = new ComponentPool&lt;Enemy&gt;(enemyPrefab, parent, maxSize: 20, preloadCount: 5);
    ///   var enemy = pool.Rent();
    ///   pool.Return(enemy);
    /// </code>
    /// </summary>
    public class ComponentPool<T> : IPool<T> where T : Component
    {
        private readonly T _prefab;
        private readonly Transform _parent;
        private readonly Queue<T> _pool;
        private readonly int _maxSize;

        public int AvailableCount => _pool.Count;
        public int MaxSize => _maxSize;

        /// <summary>
        /// 创建组件池。
        /// </summary>
        /// <param name="prefab">预制体（含目标组件 T）</param>
        /// <param name="parent">池对象的父容器</param>
        /// <param name="maxSize">容量上限</param>
        /// <param name="preloadCount">预创建数量</param>
        public ComponentPool(T prefab, Transform parent = null, int maxSize = 32, int preloadCount = 0)
        {
            _prefab = prefab;
            _parent = parent;
            _maxSize = maxSize;
            _pool = new Queue<T>(maxSize);

            if (preloadCount > 0)
                Preload(preloadCount);
        }

        public T Rent()
        {
            T obj;
            if (_pool.Count > 0)
            {
                obj = _pool.Dequeue();
            }
            else
            {
                obj = Object.Instantiate(_prefab, _parent);
            }

            obj.gameObject.SetActive(true);

            foreach (var poolable in obj.GetComponents<IPoolable>())
                poolable.OnSpawn();

            return obj;
        }

        public T Rent(Vector3 position, Quaternion rotation)
        {
            var obj = Rent();
            obj.transform.SetPositionAndRotation(position, rotation);
            return obj;
        }

        public void Return(T obj)
        {
            if (obj == null) return;

            foreach (var poolable in obj.GetComponents<IPoolable>())
                poolable.OnDespawn();

            obj.gameObject.SetActive(false);

            if (_parent != null)
                obj.transform.SetParent(_parent);

            if (_pool.Count < _maxSize)
                _pool.Enqueue(obj);
            else
                Object.Destroy(obj.gameObject);
        }

        public void Preload(int count)
        {
            for (int i = 0; i < count && _pool.Count < _maxSize; i++)
            {
                var obj = Object.Instantiate(_prefab, _parent);
                obj.gameObject.SetActive(false);
                _pool.Enqueue(obj);
            }
        }

        public void Trim()
        {
            while (_pool.Count > 0)
            {
                var obj = _pool.Dequeue();
                if (obj != null) Object.Destroy(obj.gameObject);
            }
        }

        public void TrimTo(int keepCount)
        {
            while (_pool.Count > keepCount)
            {
                var obj = _pool.Dequeue();
                if (obj != null) Object.Destroy(obj.gameObject);
            }
        }
    }
}
