# Umo Object Pool (com.umo.pool)

## 概述

对象池系统。统一 `IPool<T>` 接口，支持泛型池、GameObject 池、组件池。

## 核心类

| 类 | 说明 |
|---|---|
| `IPool<T>` | 统一池接口 — Rent/Return/AvailableCount/MaxSize/Preload/Trim |
| `ObjectPool<T>` | 泛型纯 C# 对象池 |
| `GameObjectPool` | GameObject 预制体池 |
| `ComponentPool<T>` | MonoBehaviour 组件池 |
| `IPoolable` | 可选回调接口 — OnSpawn/OnDespawn |

## 使用

```csharp
using Umo.Pool;

var pool = new ObjectPool<MyClass>(() => new MyClass(), maxSize: 32, preloadCount: 8);
var obj = pool.Rent();
pool.Return(obj);

var goPool = new GameObjectPool(prefab, parent, 50, 10);
var bullet = goPool.Rent(Vector3.zero, Quaternion.identity);
goPool.Return(bullet);
```

## 依赖

- `com.umo.core` >= 0.3.0
