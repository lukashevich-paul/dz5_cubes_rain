using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(ParticleSystem), typeof(AudioSource))]
public class Explosion : MonoBehaviour, IPoolMember<Explosion>
{
    [SerializeField, Min(0.1f)] private float _lifetime = 5f;
    [SerializeField] private float _radius = 6f;
    [SerializeField] private float _force = 900f;

    private ParticleSystem _explosion;
    private AudioSource _audioSourse;

    public event Action<Explosion> EndedLifetime;

    private void Awake()
    {
        _explosion = GetComponent<ParticleSystem>();
        _audioSourse = GetComponent<AudioSource>();
    }

    public void Initialize()
    {
        gameObject.SetActive(true);
        transform.rotation = Quaternion.identity;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, _radius);

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.TryGetComponent<Rigidbody>(out Rigidbody rigidbody))
            {
                rigidbody.AddExplosionForce(_force, transform.position, _radius);
            }
        }

        _explosion.Play();
        _audioSourse.Play();

        StartCoroutine(Live());
    }

    private IEnumerator Live()
    {
        yield return new WaitForSeconds(_lifetime);
        EndedLifetime?.Invoke(this);

    }

    public void ResetParameters()
    {
        gameObject.SetActive(false);
    }
}
