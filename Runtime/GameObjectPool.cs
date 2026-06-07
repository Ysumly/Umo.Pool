// Author: Umo <3356455519@qq.com>

using System.Collections.Generic;
using UnityEngine;

namespace Umo.Pool
{
    /// <summary>
    /// GameObject 专用对象池。
    /// 自动管理 GameObject 的 SetActive 状态，支持预制体实例化和父容器。
    ///
    /// 使用方式：
    /// <code>
    ///   var pool = new GameObjectPool(bulletPrefab, transform, 20);
    ///   var bullet = pool.Rent();
    ///   pool.Return(bullet);
    /// </code>
    /// </summary>
    public class GameObjectPool : IPool<GameObject>
    {
        private readonly GameObject _prefab;
        private readonly Transform _parent;
        private readonly Queue<GameObject> _pool;
        private readonly int _maxSize;

        /// <summary> 池中当前可用对象数 </summary>
        public int AvailableCount => _pool.Count;

        /// <summary> 容量上限 </summary>
        public int MaxSize => _maxSize;

        /// <summary> 预制体引用 </summary>
        public GameObject Prefab => _prefab;

        /// <summary>
        /// 创建 GameObject 对象池。
        /// </summary>
        /// <param name="prefab">预制体</param>
        /// <param name="parent">池对象的父容器（可选）</param>
        /// <param name="maxSize">池容量上限</param>
        /// <param name="preloadCount">初始预创建数量</param>
        public GameObjectPool(GameObject prefab, Transform parent = null, int maxSize = 32, int preloadCount = 0)
        {
            _prefab = prefab;
            _parent = parent;
            _maxSize = maxSize;
            _pool = new Queue<GameObject>(maxSize);

            if (preloadCount > 0)
                Preload(preloadCount);
        }

        /// <summary>
        /// 从池中取出一个 GameObject。
        /// 若池为空则实例化新对象。
        /// </summary>
        public GameObject Rent()
        {
            GameObject obj;
            if (_pool.Count > 0)
            {
                obj = _pool.Dequeue();
            }
            else
            {
                obj = Object.Instantiate(_prefab, _parent);
            }

            obj.SetActive(true);

            // 触发接口回调
            foreach (var poolable in obj.GetComponents<IPoolable>())
                poolable.OnSpawn();

            return obj;
        }

        /// <summary>
        /// 取出 GameObject 并设置位置和旋转。
        /// </summary>
        public GameObject Rent(Vector3 position, Quaternion rotation)
        {
            var obj = Rent();
            obj.transform.SetPositionAndRotation(position, rotation);
            return obj;
        }

        /// <summary>
        /// 将 GameObject 归还到池中。
        /// </summary>
        public void Return(GameObject obj)
        {
            if (obj == null) return;

            // 触发接口回调
            foreach (var poolable in obj.GetComponents<IPoolable>())
                poolable.OnDespawn();

            obj.SetActive(false);

            if (_parent != null)
                obj.transform.SetParent(_parent);

            if (_pool.Count < _maxSize)
            {
                _pool.Enqueue(obj);
            }
            else
            {
                Object.Destroy(obj);  // 超出上限，直接销毁
            }
        }

        /// <summary>
        /// 预创建指定数量的对象。
        /// </summary>
        public void Preload(int count)
        {
            for (int i = 0; i < count && _pool.Count < _maxSize; i++)
            {
                var obj = Object.Instantiate(_prefab, _parent);
                obj.SetActive(false);
                _pool.Enqueue(obj);
            }
        }

        /// <summary>
        /// 清空池中所有缓存对象（直接销毁）。
        /// </summary>
        public void Trim()
        {
            while (_pool.Count > 0)
            {
                var obj = _pool.Dequeue();
                if (obj != null)
                    Object.Destroy(obj);
            }
        }

        /// <summary>
        /// 清理多余对象，只保留指定数量。
        /// </summary>
        public void TrimTo(int keepCount)
        {
            while (_pool.Count > keepCount)
            {
                var obj = _pool.Dequeue();
                if (obj != null)
                    Object.Destroy(obj);
            }
        }
    }
}
