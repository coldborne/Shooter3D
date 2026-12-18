using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private readonly int MinHealth = 0;
    [SerializeField] private readonly int MaxHealth = 100; 

    private Health _health;

    private void Awake()
    {
        _health = new Health(MinHealth, MaxHealth);
    }

    public void TakeDamage(int damage)
    {
        _health.TryTakeDamage(damage);
        Debug.Log($"Получен урон. Сейчас здоровье: {_health.GetValue()}");
    }
}
