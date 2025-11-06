using UnityEngine;

public class SpawnerMember : MonoBehaviour, ISpawnerMember
{
    protected int _createdCount = 0;
    protected int _spawnedCount = 0;

    public virtual int GetCreatedCount()
    {
        return _createdCount;
    }

    public virtual int GetSpawnedCount()
    {
        return _spawnedCount;
    }

    public virtual int GetActiveCount()
    {
        return 0;
    }
}
