using System;
using UnityEngine;

[RequireComponent(typeof(Rotator))]
[RequireComponent(typeof(PathFollower))]
[RequireComponent(typeof(PlayerDetector))]
[RequireComponent(typeof(Appearance))]
public class Enemy : MonoBehaviour, IDamagable, IHealable
{
    [SerializeField] private Weapon _weapon;
    [SerializeField] private Catalog _catalog;

    [SerializeField] private int _minHealth = 0;
    [SerializeField] private int _maxHealth = 50;
    [SerializeField] private int _scoreReward = 100;

    [SerializeField] private PatrolSettings _patrolSettings = new PatrolSettings();
    [SerializeField] private ChaseSettings _chaseSettings = new ChaseSettings();

    private Health _health;
    private Appearance _appearance;
    private StateMachine _stateMachine;

    public event Action<Enemy> Died;

    public float HealthRatio => _health.Ratio;
    public int ScoreReward => _scoreReward;

    private void Awake()
    {
        _health = new Health(_minHealth, _maxHealth);
        _appearance = GetComponent<Appearance>();

        Rotator rotator = GetComponent<Rotator>();
        PathFollower pathFollower = GetComponent<PathFollower>();
        PlayerDetector playerDetector = GetComponent<PlayerDetector>();

        _stateMachine = new StateMachine();
        _stateMachine.AddState(new PatrolState(_stateMachine, transform, pathFollower, rotator,
            playerDetector, _patrolSettings));
        _stateMachine.AddState(new ChaseState(_stateMachine, transform, pathFollower, rotator,
            playerDetector, _weapon, _chaseSettings));
    }

    private void OnEnable()
    {
        _health.Changed += ShowHealth;
        _health.Died += Die;
    }

    private void OnDisable()
    {
        _health.Changed -= ShowHealth;
        _health.Died -= Die;
    }

    private void Start()
    {
        EquipRandomWeapon();
        _weapon.SetEmotion(_chaseSettings.GetRandomEmotion());
        _stateMachine.SetState<PatrolState>();
    }

    private void Update()
    {
        _stateMachine.Update();
    }

    public bool TryTakeDamage(Hit hit)
    {
        return _health.TryTakeDamage(hit.Amount);
    }

    public bool TryHeal(Hit hit)
    {
        return _health.Heal(hit.Amount);
    }

    private void EquipRandomWeapon()
    {
        if (_catalog == null || _catalog.Weapons.Count == 0)
        {
            return;
        }

        _appearance.SetWeapon(_catalog.Weapons[UnityEngine.Random.Range(0, _catalog.Weapons.Count)]);
    }

    private void ShowHealth()
    {
        _appearance.ShowHealth(_health.Ratio);
    }

    private void Die()
    {
        Died?.Invoke(this);
        Destroy(gameObject);
    }
}
