using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class PatrolState : IState
{
    private readonly StateMachine _stateMachine;
    private readonly Transform _transform;
    private readonly PathFollower _pathFollower;
    private readonly Rotator _rotator;
    private readonly PlayerDetector _playerDetector;
    private readonly PatrolSettings _settings;

    private readonly Queue<Vector3> _visitedPoints = new Queue<Vector3>();
    private readonly NavMeshPath _path = new NavMeshPath();

    private bool _isWaiting;
    private float _waitTimeLeft;
    private float _walkTime;
    private Vector3 _lookDirection;

    public PatrolState(StateMachine stateMachine, Transform transform, PathFollower pathFollower,
        Rotator rotator, PlayerDetector playerDetector, PatrolSettings settings)
    {
        _stateMachine = stateMachine;
        _transform = transform;
        _pathFollower = pathFollower;
        _rotator = rotator;
        _playerDetector = playerDetector;
        _settings = settings;
    }

    public void Enter()
    {
        _playerDetector.ForgetTarget();
        StartWaiting();
    }

    public void Update()
    {
        if (_playerDetector.TryDetectPlayer())
        {
            _stateMachine.SetState<ChaseState>();
            return;
        }

        if (_isWaiting)
        {
            LookAround();
        }
        else
        {
            Walk();
        }
    }

    public void Exit()
    {
        _pathFollower.Stop();
    }

    private void LookAround()
    {
        _rotator.RotateTowards(_lookDirection);
        _waitTimeLeft -= Time.deltaTime;

        if (_waitTimeLeft <= 0f)
        {
            GoToNextPoint();
        }
    }

    private void Walk()
    {
        _rotator.RotateTowards(_pathFollower.Direction);
        _walkTime += Time.deltaTime;

        if (_pathFollower.HasArrived || _walkTime >= _settings.MaxWalkTime)
        {
            StartWaiting();
        }
    }

    private void StartWaiting()
    {
        _isWaiting = true;
        _pathFollower.Stop();
        RememberPoint(_transform.position);

        _waitTimeLeft = Random.Range(_settings.MinWaitTime, _settings.MaxWaitTime);

        float lookAngle = Random.Range(-_settings.LookAroundAngle, _settings.LookAroundAngle);
        _lookDirection = Quaternion.Euler(0f, lookAngle, 0f) * _transform.forward;
    }

    private void GoToNextPoint()
    {
        if (TryChoosePoint(out Vector3 point) && _pathFollower.TrySetDestination(point))
        {
            _isWaiting = false;
            _walkTime = 0f;
        }
        else
        {
            StartWaiting();
        }
    }

    private bool TryChoosePoint(out Vector3 bestPoint)
    {
        bestPoint = _transform.position;
        float bestScore = float.MinValue;
        bool isFound = false;

        for (int candidateIndex = 0; candidateIndex < _settings.CandidatePointCount; candidateIndex++)
        {
            if (TryGetReachablePoint(out Vector3 point) == false)
            {
                continue;
            }

            float score = Evaluate(point);

            if (score > bestScore)
            {
                bestScore = score;
                bestPoint = point;
                isFound = true;
            }
        }

        return isFound;
    }

    private bool TryGetReachablePoint(out Vector3 point)
    {
        Vector2 randomDirection = Random.insideUnitCircle.normalized;
        float distance = Random.Range(_settings.MinPointDistance, _settings.MaxPointDistance);
        Vector3 candidate = _transform.position + new Vector3(randomDirection.x, 0f, randomDirection.y) * distance;

        point = candidate;

        if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, _settings.SampleDistance, NavMesh.AllAreas) == false)
        {
            return false;
        }

        point = hit.position;

        return NavMesh.CalculatePath(_transform.position, point, NavMesh.AllAreas, _path)
            && _path.status == NavMeshPathStatus.PathComplete;
    }

    private float Evaluate(Vector3 point)
    {
        Vector3 direction = (point - _transform.position).normalized;
        float forwardBonus = Vector3.Dot(_transform.forward, direction) * _settings.ForwardPreference;

        return GetDistanceToNearestVisitedPoint(point) + forwardBonus;
    }

    private float GetDistanceToNearestVisitedPoint(Vector3 point)
    {
        float nearestDistance = _settings.MaxPointDistance;

        foreach (Vector3 visitedPoint in _visitedPoints)
        {
            nearestDistance = Mathf.Min(nearestDistance, Vector3.Distance(point, visitedPoint));
        }

        return nearestDistance;
    }

    private void RememberPoint(Vector3 point)
    {
        _visitedPoints.Enqueue(point);

        if (_visitedPoints.Count > _settings.VisitedPointMemoryCount)
        {
            _visitedPoints.Dequeue();
        }
    }
}
