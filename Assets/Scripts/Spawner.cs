using System.Collections;
using UnityEngine;
using UnityEngine.Pool;
using Random = UnityEngine.Random;

public class Spawner : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float _delay = 1f;
    [SerializeField, Min(0.1f)] private float _spawnWidth = 5f;
    [SerializeField, Min(0.1f)] private float _spawnHeight = 1f;
    [SerializeField, Min(0)] private int _minSpawnCount = 1;
    [SerializeField, Min(1)] private int _maxSpawnCount = 5;

    [Space]
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;
    [SerializeField] private ExplosionSpawner _explosionSpawner;

    private Coroutine _coroutine;

#if UNITY_EDITOR
    [ContextMenu("Fill children in spawners")]
    private void FillSpawners()
    {
        _cubeSpawner = GetComponentInChildren<CubeSpawner>();
        _bombSpawner = GetComponentInChildren<BombSpawner>();
        _explosionSpawner = GetComponentInChildren<ExplosionSpawner>();
    }
#endif

    private void OnEnable()
    {
        _coroutine = StartCoroutine(Routine());
        _cubeSpawner.PoolRelease += ShowBomb;
        _bombSpawner.PoolRelease += ShowExploid;
    }

    private void OnDisable()
    {
        StopCoroutine(_coroutine);

        _cubeSpawner.PoolRelease -= ShowBomb;
        _bombSpawner.PoolRelease -= ShowExploid;
    }

    private void ShowBomb(Cube cube)
    {
        _bombSpawner.SpawnFromPool(cube.transform.position);
    }

    private void ShowExploid(Bomb bomb)
    {
        _explosionSpawner.SpawnFromPool(bomb.transform.position);
    }

    private Vector3 RandonPosition()
    {
        float x = Random.Range(-_spawnWidth, _spawnWidth);
        float y = Random.Range(-_spawnHeight, _spawnHeight);
        float z = Random.Range(-_spawnWidth, _spawnWidth);

        return new Vector3(x, y, z);
    }

    private IEnumerator Routine()
    {
        var wait = new WaitForSeconds(_delay);

        while (enabled)
        {
            int spawnCount = Random.Range(_minSpawnCount, _maxSpawnCount);

            for (int i = 0; i < spawnCount; i++)
            {
                _cubeSpawner.SpawnFromPool(transform.position + RandonPosition());
            }

            yield return wait;
        }
    }
}
