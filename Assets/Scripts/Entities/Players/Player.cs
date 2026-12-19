using System;
using UnityEngine;

[RequireComponent(typeof(Mover))]
public class Player : MonoBehaviour, IDamagable
{
    [SerializeField] private InputReader _inputReader;

    [SerializeField] private int MinHealth = 0;
    [SerializeField] private int MaxHealth = 100;

    private Mover _mover;
    private Health _health;
    private Vector2 _inputDirection;

    public event Action Died;

    private void Awake()
    {
        _health = new Health(MinHealth, MaxHealth);
        _mover = GetComponent<Mover>();
    }

    void OnEnable()
    {
        _health.Died += Die;
        _inputReader.MoveDirectionChanged += SetMoveDirection;
    }

    private void OnDisable()
    {
        _health.Died -= Die;
        _inputReader.MoveDirectionChanged -= SetMoveDirection;
    }

    private void Update()
    {
        Move();
    }

    public bool TryTakeDamage(int damage)
    {
        return _health.TryTakeDamage(damage);
    }

    private void Move()
    {
        Vector3 direction = transform.right * _inputDirection.x + transform.forward * _inputDirection.y;
        _mover.Move(direction);
    }

    private void Die()
    {
        Died?.Invoke();
    }

    private void SetMoveDirection(Vector2 direction)
    {
        _inputDirection = direction;
    }
}
