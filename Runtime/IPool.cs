// Author: Umo <3356455519@qq.com>

namespace Umo.Pool
{
    /// <summary>
    /// 对象池统一接口。
    /// 所有对象池（泛型池、GameObject 池、组件池等）实现此接口。
    /// </summary>
    public interface IPool<T>
    {
        /// <summary> 从池中取出一个对象 </summary>
        T Rent();

        /// <summary> 将对象归还到池中 </summary>
        void Return(T item);

        /// <summary> 池中当前可用对象数 </summary>
        int AvailableCount { get; }

        /// <summary> 池容量上限 </summary>
        int MaxSize { get; }

        /// <summary> 预创建指定数量对象 </summary>
        void Preload(int count);

        /// <summary> 清空池中所有缓存对象 </summary>
        void Trim();
    }
}
