using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Mover))]
[RequireComponent(typeof(Rotator))]
[RequireComponent(typeof(Appearance))]
public class Player : MonoBehaviour, IDamagable, IHealable
{
    [SerializeField] private InputReader _inputReader;
    [SerializeField] private Weapon _weapon;
    [SerializeField] private Camera _camera;
    [SerializeField] private Emotion[] _emotions;

    [SerializeField] private int _minHealth = 0;
    [SerializeField] private int _maxHealth = 100;
    [SerializeField] private float _lookSensitivity = 0.15f;

    private Mover _mover;
    private Rotator _rotator;
    private Appearance _appearance;
    private Health _health;
    private Vector2 _inputDirection;

    public event Action Died;
    public event Action<int, int> HealthChanged;
    public event Action<Hit> Damaged;

    public float HealthRatio => _health.Ratio;
    public int Health => _health.Value;
    public int MaxHealth => _health.Max;
    public Weapon Weapon => _weapon;
    public Camera Camera => _camera;
    public IReadOnlyList<Emotion> Emotions => _emotions;
    public Appearance Appearance => _appearance;

    private void Awake()
    {
        _health = new Health(_minHealth, _maxHealth);
        _mover = GetComponent<Mover>();
        _rotator = GetComponent<Rotator>();
        _appearance = GetComponent<Appearance>();
    }

    private void OnEnable()
    {
        _health.Changed += ShowHealth;
        _health.Died += Die;
        _inputReader.MoveDirectionChanged += SetMoveDirection;
        _inputReader.LookDeltaReceived += Turn;
        _inputReader.AttackButtonPressed += Shoot;
        _inputReader.EmotionSelected += SelectEmotion;
    }

    private void OnDisable()
    {
        _health.Changed -= ShowHealth;
        _health.Died -= Die;
        _inputReader.MoveDirectionChanged -= SetMoveDirection;
        _inputReader.LookDeltaReceived -= Turn;
        _inputReader.AttackButtonPressed -= Shoot;
        _inputReader.EmotionSelected -= SelectEmotion;
    }

    private void Start()
    {
        SelectEmotion(0);
    }

    private void Update()
    {
        Move();
    }

    public bool TryTakeDamage(Hit hit)
    {
        if (_health.TryTakeDamage(hit.Amount) == false)
        {
            return false;
        }

        Damaged?.Invoke(hit);
        return true;
    }

    public bool TryHeal(Hit hit)
    {
        return _health.Heal(hit.Amount);
    }

    private void Move()
    {
        Vector3 direction = transform.right * _inputDirection.x + transform.forward * _inputDirection.y;
        _mover.Move(direction);
    }

    private void Turn(Vector2 lookDelta)
    {
        _rotator.Rotate(lookDelta.x * _lookSensitivity);
    }

    private void SelectEmotion(int emotionIndex)
    {
        if (emotionIndex >= 0 && emotionIndex < _emotions.Length)
        {
            _weapon.SetEmotion(_emotions[emotionIndex]);
        }
    }

    private void Shoot()
    {
        _weapon.TryShoot();
    }

    private void ShowHealth()
    {
        _appearance.ShowHealth(_health.Ratio);
        HealthChanged?.Invoke(_health.Value, _health.Max);
    }

    private void Die()
    {
        _inputDirection = Vector2.zero;
        enabled = false;
        Died?.Invoke();
    }

    private void SetMoveDirection(Vector2 direction)
    {
        _inputDirection = direction;
    }
}