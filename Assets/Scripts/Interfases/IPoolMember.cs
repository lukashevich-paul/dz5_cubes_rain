using System;

public interface IPoolMember<T>
{
    public event Action<T> EndedLifetime;

    public void Initialize();
    public void ResetParameters();
}
