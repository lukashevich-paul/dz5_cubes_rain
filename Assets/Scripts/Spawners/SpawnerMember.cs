using System;
using UnityEngine;

public class SpawnerMember : MonoBehaviour
{
    protected int CreatedCount = 0;
    protected int SpawnedCount = 0;

    public event Action ChangedCountInPool;

    public virtual int GetCreatedCount()
    {
        return CreatedCount;
    }

    public virtual int GetSpawnedCount()
    {
        return SpawnedCount;
    }

    public virtual int GetActiveCount()
    {
        return 0;
    }

    public virtual void SpawnFromPool(Vector3 position) { }

    protected virtual void ChangedCountInPoolAction()
    {
        ChangedCountInPool?.Invoke();
    }
}
