using UnityEngine;

public class ChaseState : IState
{
    private readonly StateMachine _stateMachine;
    private readonly Transform _transform;
    private readonly PathFollower _pathFollower;
    private readonly Rotator _rotator;
    private readonly PlayerDetector _playerDetector;
    private readonly Weapon _weapon;
    private readonly ChaseSettings _settings;

    private float _timeWithoutSight;
    private float _repathTimeLeft;
    private Vector3 _lastSeenPosition;

    public ChaseState(StateMachine stateMachine, Transform transform, PathFollower pathFollower,
        Rotator rotator, PlayerDetector playerDetector, Weapon weapon, ChaseSettings settings)
    {
        _stateMachine = stateMachine;
        _transform = transform;
        _pathFollower = pathFollower;
        _rotator = rotator;
        _playerDetector = playerDetector;
        _weapon = weapon;
        _settings = settings;
    }

    public void Enter()
    {
        _timeWithoutSight = 0f;
        _repathTimeLeft = 0f;

        if (_playerDetector.HasTarget)
        {
            _lastSeenPosition = _playerDetector.TargetPosition;
        }
    }

    public void Update()
    {
        if (_playerDetector.HasTarget == false)
        {
            _stateMachine.SetState<PatrolState>();
            return;
        }

        bool canSeeTarget = _playerDetector.CanSeeTarget();

        if (canSeeTarget)
        {
            _timeWithoutSight = 0f;
            _lastSeenPosition = _playerDetector.TargetPosition;
        }
        else
        {
            _timeWithoutSight += Time.deltaTime;

            if (_timeWithoutSight >= _settings.LoseSightTime)
            {
                _stateMachine.SetState<PatrolState>();
                return;
            }
        }

        Vector3 toTarget = _lastSeenPosition - _transform.position;

        if (canSeeTarget && toTarget.magnitude <= _settings.AttackDistance)
        {
            Attack(toTarget);
        }
        else
        {
            Pursue(canSeeTarget ? toTarget : _pathFollower.Direction);
        }
    }

    public void Exit()
    {
        _pathFollower.Stop();
    }

    private void Attack(Vector3 toTarget)
    {
        _pathFollower.Stop();
        _repathTimeLeft = 0f;
        _rotator.RotateTowards(toTarget);

        Vector3 horizontalToTarget = Vector3.ProjectOnPlane(toTarget, Vector3.up);

        if (Vector3.Angle(_transform.forward, horizontalToTarget) <= _settings.AimAngle)
        {
            if (_weapon.TryShoot())
            {
                _weapon.SetEmotion(_settings.GetRandomEmotion());
            }
        }
    }

    private void Pursue(Vector3 lookDirection)
    {
        _repathTimeLeft -= Time.deltaTime;

        if (_repathTimeLeft <= 0f)
        {
            _pathFollower.TrySetDestination(_lastSeenPosition);
            _repathTimeLeft = _settings.RepathInterval;
        }

        _rotator.RotateTowards(lookDirection);
    }
}
