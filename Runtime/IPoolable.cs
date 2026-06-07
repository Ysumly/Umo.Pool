// Author: Umo <3356455519@qq.com>

namespace Umo.Pool
{
    /// <summary>
    /// 对象池回调接口。
    /// 对象实现此接口后，在被取出/归还时自动接收回调。
    /// </summary>
    public interface IPoolable
    {
        /// <summary> 对象被从池中取出时调用 </summary>
        void OnSpawn();

        /// <summary> 对象被归还到池中时调用 </summary>
        void OnDespawn();
    }
}
