using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    private const int MaxFoundColliderCount = 8;

    [SerializeField] private Transform _eyes;
    [SerializeField] private float _viewDistance = 20f;
    [SerializeField] private float _viewAngle = 120f;
    [SerializeField] private LayerMask _playerLayerMask;
    [SerializeField] private LayerMask _obstacleLayerMask;

    private readonly Collider[] _foundColliders = new Collider[MaxFoundColliderCount];

    private Collider _target;

    public bool HasTarget => _target != null;

    public Vector3 TargetPosition => _target.bounds.center;

    public bool TryDetectPlayer()
    {
        int foundCount = Physics.OverlapSphereNonAlloc(_eyes.position, _viewDistance, _foundColliders,
            _playerLayerMask, QueryTriggerInteraction.Ignore);

        for (int colliderIndex = 0; colliderIndex < foundCount; colliderIndex++)
        {
            Collider candidate = _foundColliders[colliderIndex];

            if (candidate.TryGetComponent(out Player _) && IsInViewAngle(candidate) && CanSee(candidate))
            {
                _target = candidate;
                return true;
            }
        }

        return false;
    }

    public bool CanSeeTarget()
    {
        return HasTarget && CanSee(_target);
    }

    public void ForgetTarget()
    {
        _target = null;
    }

    private bool IsInViewAngle(Collider candidate)
    {
        Vector3 toCandidate = Vector3.ProjectOnPlane(candidate.bounds.center - _eyes.position, Vector3.up);
        Vector3 lookDirection = Vector3.ProjectOnPlane(_eyes.forward, Vector3.up);

        return Vector3.Angle(lookDirection, toCandidate) <= _viewAngle / 2f;
    }

    private bool CanSee(Collider candidate)
    {
        Vector3 candidatePosition = candidate.bounds.center;

        if (Vector3.Distance(_eyes.position, candidatePosition) > _viewDistance)
        {
            return false;
        }

        return Physics.Linecast(_eyes.position, candidatePosition, _obstacleLayerMask,
            QueryTriggerInteraction.Ignore) == false;
    }
}
