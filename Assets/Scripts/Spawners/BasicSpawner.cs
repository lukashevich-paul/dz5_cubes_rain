using System;
using UnityEngine;
using UnityEngine.Pool;

public abstract class BasicSpawner<T> : SpawnerMember where T : MonoBehaviour, IPoolMember<T>
{
    public ObjectPool<T> Pool;

    [SerializeField] protected T Prefab;

    protected int _defaultCapasity = 40;
    protected int _maxSize = 40;

    public event Action<T> PoolRelease;

    protected void Awake()
    {
        Pool = new ObjectPool<T>(
            createFunc: () => InstantiateItem(Prefab),
            actionOnGet: (obj) => ActionOnGet(obj),
            actionOnRelease: (obj) => obj.ResetParameters(),
            actionOnDestroy: (obj) => Destroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: _defaultCapasity,
            maxSize: _maxSize
        );
    }

    public override int GetActiveCount()
    {
        return Pool.CountActive;
    }

    protected virtual T InstantiateItem(T prefab)
    {
        T item = Instantiate(prefab);
        _createdCount++;

        return item;
    }

    protected virtual void ActionOnGet(T item)
    {
        _spawnedCount++;
        item.Initialize();
        item.EndedLifetime += Release;
    }

    protected virtual void Release(T item)
    {
        PoolRelease?.Invoke(item);
        item.EndedLifetime -= Release;
        Pool.Release(item);
    }
}
