using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

[RequireComponent(typeof(Rigidbody), typeof(Painter))]
public class Bomb : MonoBehaviour, IPoolMember<Bomb>
{
    [SerializeField] private float _minLifetime = 2f;
    [SerializeField] private float _maxLifetime = 5f;
    [SerializeField] private Painter _painter;
    [SerializeField] private Rigidbody _rigidbody;
    
    public event Action<Bomb> EndedLifetime;

    private void Awake()
    {
        _painter = GetComponent<Painter>();
        _rigidbody = GetComponent<Rigidbody>();
    }

    private IEnumerator Live()
    {
        float lifeTime = Random.Range(_minLifetime, _maxLifetime);

        yield return new WaitForSeconds(lifeTime);

        EndedLifetime?.Invoke(this);
    }

    public void ResetParameters()
    {
        _rigidbody.velocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;

        _painter.ResetColor();

        gameObject.SetActive(false);
    }

    public void Initialize()
    {
        gameObject.SetActive(true);

        StartCoroutine(Live());
        _painter.BecomeTransparent();
    }
}
