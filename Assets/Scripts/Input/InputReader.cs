using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _attackAction;

    public event Action AttackButtonPressed;
    public event Action<Vector2> MoveDirectionChanged;

    private Vector2 _moveDirection;

    private void Update()
    {
        ReadPointer();
        ReadMoveDirection();
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
    }

    private void ReadPointer()
    {
        Pointer pointer = Pointer.current;

        if (pointer == null)
        {
            return;
        }

        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame)
        {
            AttackButtonPressed?.Invoke();
        }
    }

    private void ReadMoveDirection()
    {
        Vector2 direction = _moveAction.action.ReadValue<Vector2>();

        if (direction != _moveDirection)
        {
            _moveDirection = direction;
            MoveDirectionChanged?.Invoke(_moveDirection);
        }
    }
}
