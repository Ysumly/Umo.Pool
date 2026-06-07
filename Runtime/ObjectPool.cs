// Author: Umo <3356455519@qq.com>

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Umo.Pool
{
    /// <summary>
    /// 泛型对象池。
    /// 适用于任意 class 类型对象的重用，减少 GC 分配。
    ///
    /// 使用方式：
    /// <code>
    ///   var pool = new ObjectPool&lt;MyClass&gt;(() => new MyClass(), null, 10);
    ///   var obj = pool.Rent();
    ///   pool.Return(obj);
    /// </code>
    /// </summary>
    public class ObjectPool<T> : IPool<T> where T : class
    {
        private readonly Stack<T> _pool;
        private readonly Func<T> _createFunc;
        private readonly Action<T> _onRent;
        private readonly Action<T> _onReturn;
        private readonly int _maxSize;

        /// <summary> 池中当前可用对象数 </summary>
        public int AvailableCount => _pool.Count;

        /// <summary> 池中出租中的对象数（近似值） </summary>
        public int RentedCount { get; private set; }

        /// <summary> 池容量上限 </summary>
        public int MaxSize => _maxSize;

        /// <summary>
        /// 创建对象池。
        /// </summary>
        /// <param name="createFunc">对象创建工厂</param>
        /// <param name="onRent">对象被取出时的回调</param>
        /// <param name="onReturn">对象被归还时的回调</param>
        /// <param name="maxSize">池容量上限（超出时归还的对象将被丢弃）</param>
        /// <param name="preloadCount">初始预创建数量</param>
        public ObjectPool(
            Func<T> createFunc,
            Action<T> onRent = null,
            Action<T> onReturn = null,
            int maxSize = 32,
            int preloadCount = 0)
        {
            _createFunc = createFunc ?? throw new ArgumentNullException(nameof(createFunc));
            _onRent = onRent;
            _onReturn = onReturn;
            _maxSize = maxSize;
            _pool = new Stack<T>(maxSize);

            Preload(preloadCount);
        }

        /// <summary>
        /// 从池中取出一个对象。若池为空则创建新对象。
        /// </summary>
        public T Rent()
        {
            T obj;
            if (_pool.Count > 0)
            {
                obj = _pool.Pop();
            }
            else
            {
                obj = _createFunc();
            }

            RentedCount++;

            // 触发接口回调
            if (obj is IPoolable poolable)
                poolable.OnSpawn();

            _onRent?.Invoke(obj);
            return obj;
        }

        /// <summary>
        /// 将对象归还到池中。
        /// </summary>
        public void Return(T obj)
        {
            if (obj == null) return;

            RentedCount--;

            // 触发接口回调
            if (obj is IPoolable poolable)
                poolable.OnDespawn();

            _onReturn?.Invoke(obj);

            if (_pool.Count < _maxSize)
            {
                _pool.Push(obj);
            }
            // 超出上限，丢弃对象（由 GC 回收）
        }

        /// <summary>
        /// 预创建指定数量的对象放入池中。
        /// </summary>
        public void Preload(int count)
        {
            for (int i = 0; i < count && _pool.Count < _maxSize; i++)
            {
                var obj = _createFunc();
                _onReturn?.Invoke(obj);
                _pool.Push(obj);
            }
        }

        /// <summary>
        /// 清理池中所有缓存对象（出租中的对象不受影响）。
        /// </summary>
        public void Trim()
        {
            _pool.Clear();
        }

        /// <summary>
        /// 清理池中多余的对象，只保留指定数量。
        /// </summary>
        public void TrimTo(int keepCount)
        {
            while (_pool.Count > keepCount)
                _pool.Pop();
        }
    }
}
