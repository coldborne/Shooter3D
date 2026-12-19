using System;
using UnityEngine;

public class Player : MonoBehaviour, IDamagable
{
    [SerializeField] private readonly int MinHealth = 0;
    [SerializeField] private readonly int MaxHealth = 100; 

    private Health _health;

    public event Action Died;

    private void Awake()
    {
        _health = new Health(MinHealth, MaxHealth);
    }

    void OnEnable()
    {
        _health.Died += Die;
    }

    private void OnDisable()
    {
        _health.Died -= Die;
    }

    private void Die()
    {
        Died?.Invoke();
    }

    public bool TryTakeDamage(int damage)
    {
        return _health.TryTakeDamage(damage);
    }
}
