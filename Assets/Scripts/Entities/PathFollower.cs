using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Mover))]
public class PathFollower : MonoBehaviour
{
    private NavMeshAgent _agent;
    private Mover _mover;

    public Vector3 Direction { get; private set; }

    public bool HasArrived => _agent.pathPending == false
        && (_agent.hasPath == false || _agent.remainingDistance <= _agent.stoppingDistance);

    private void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
        _mover = GetComponent<Mover>();

        _agent.updatePosition = false;
        _agent.updateRotation = false;
        _agent.speed = _mover.Speed;
    }

    private void Update()
    {
        _agent.nextPosition = transform.position;
        Direction = _agent.speed > 0f ? _agent.desiredVelocity / _agent.speed : Vector3.zero;

        _mover.Move(Direction);
    }

    public bool TrySetDestination(Vector3 destination)
    {
        if (_agent.isOnNavMesh == false)
        {
            return false;
        }

        return _agent.SetDestination(destination);
    }

    public void Stop()
    {
        if (_agent.isOnNavMesh)
        {
            _agent.ResetPath();
        }
    }
}
