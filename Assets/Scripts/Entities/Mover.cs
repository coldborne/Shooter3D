using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Mover : MonoBehaviour
{
    private const float MaxDirectionLength = 1f;

    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _groundedVerticalSpeed = -2f;

    private CharacterController _characterController;
    private float _verticalSpeed;

    public float Speed => _speed;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    public void Move(Vector3 direction)
    {
        Vector3 horizontalDirection = Vector3.ProjectOnPlane(direction, Vector3.up);
        horizontalDirection = Vector3.ClampMagnitude(horizontalDirection, MaxDirectionLength);

        UpdateVerticalSpeed();

        Vector3 velocity = horizontalDirection * _speed + Vector3.up * _verticalSpeed;
        _characterController.Move(velocity * Time.deltaTime);
    }

    private void UpdateVerticalSpeed()
    {
        if (_characterController.isGrounded && _verticalSpeed < 0)
        {
            _verticalSpeed = _groundedVerticalSpeed;
        }
        else
        {
            _verticalSpeed += Physics.gravity.y * Time.deltaTime;
        }
    }
}