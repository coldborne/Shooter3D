using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(CharacterController))]
public class CharacterAnimator : MonoBehaviour
{
    public const string IsMovingParameter = "IsMoving";
    public const string MoveSpeedParameter = "MoveSpeed";

    private static readonly int IsMovingId = Animator.StringToHash(IsMovingParameter);
    private static readonly int MoveSpeedId = Animator.StringToHash(MoveSpeedParameter);

    [SerializeField] private Appearance _appearance;
    [SerializeField] private float _referenceSpeed = 5f;
    [SerializeField] private float _moveThreshold = 0.3f;
    [SerializeField] private float _minSpeedMultiplier = 0.6f;
    [SerializeField] private float _maxSpeedMultiplier = 1.5f;

    private Animator _animator;
    private CharacterController _characterController;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _characterController = GetComponent<CharacterController>();
    }

    private void OnEnable()
    {
        _appearance.LookChanged += Rebind;
    }

    private void OnDisable()
    {
        _appearance.LookChanged -= Rebind;
    }

    private void Start()
    {
        _animator.Rebind();
    }

    private void Update()
    {
        Vector3 velocity = _characterController.velocity;
        velocity.y = 0f;
        float speed = velocity.magnitude;

        _animator.SetBool(IsMovingId, speed > _moveThreshold);
        _animator.SetFloat(MoveSpeedId, Mathf.Clamp(speed / _referenceSpeed, _minSpeedMultiplier, _maxSpeedMultiplier));
    }

    private void Rebind(CharacterLook look)
    {
        _animator.Rebind();
    }
}
