using System;
using UnityEngine;
using UnityEngine.Pool;

public abstract class BasicSpawner<T> : SpawnerMember where T : MonoBehaviour, IPoolMember<T>
{
    protected ObjectPool<T> Pool;

    [SerializeField] protected T Prefab;

    protected int _defaultCapasity = 40;
    protected int _maxSize = 40;

    public event Action<T> PoolRelease;

    protected void Awake()
    {
        Pool = new ObjectPool<T>(
            createFunc: () => InstantiateItem(Prefab),
            actionOnGet: (obj) => SpawnItem(obj),
            actionOnRelease: (obj) => obj.ResetParameters(),
            actionOnDestroy: (obj) => Destroy(obj.gameObject),
            collectionCheck: true,
            defaultCapacity: _defaultCapasity,
            maxSize: _maxSize
        );
    }

    public override int GetActiveCount()
    {
        return (Pool != null) ? Pool.CountActive : 0;
    }

    public override void SpawnFromPool(Vector3 position)
    {
        T item = Pool.Get();
        item.transform.position = position;
    }

    protected virtual T InstantiateItem(T prefab)
    {
        T item = Instantiate(prefab);
        CreatedCount++;

        ChangedCountInPoolAction();

        return item;
    }

    protected virtual void SpawnItem(T item)
    {
        SpawnedCount++;
        item.Initialize();
        ChangedCountInPoolAction();
        item.EndedLifetime += Release;
    }

    protected virtual void Release(T item)
    {
        ChangedCountInPoolAction();
        PoolRelease?.Invoke(item);
        item.EndedLifetime -= Release;
        Pool.Release(item);
    }
}
