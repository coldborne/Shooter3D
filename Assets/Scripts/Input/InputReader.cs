using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _lookAction;
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private InputActionReference[] _emotionActions;

    public event Action AttackButtonPressed;
    public event Action<Vector2> MoveDirectionChanged;
    public event Action<Vector2> LookDeltaReceived;
    public event Action<int> EmotionSelected;

    private Vector2 _moveDirection;

    private void Update()
    {
        ReadPointer();
        ReadMoveDirection();
        ReadLookDelta();
        ReadEmotionSelection();
    }

    private void OnEnable()
    {
        _moveAction.action.Enable();
        _lookAction.action.Enable();
        _attackAction.action.Enable();

        foreach (InputActionReference emotionAction in _emotionActions)
        {
            emotionAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        _moveAction.action.Disable();
        _lookAction.action.Disable();
        _attackAction.action.Disable();

        foreach (InputActionReference emotionAction in _emotionActions)
        {
            emotionAction.action.Disable();
        }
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

    private void ReadLookDelta()
    {
        Vector2 lookDelta = _lookAction.action.ReadValue<Vector2>();

        if (lookDelta != Vector2.zero)
        {
            LookDeltaReceived?.Invoke(lookDelta);
        }
    }

    private void ReadEmotionSelection()
    {
        for (int emotionIndex = 0; emotionIndex < _emotionActions.Length; emotionIndex++)
        {
            if (_emotionActions[emotionIndex].action.WasPressedThisFrame())
            {
                EmotionSelected?.Invoke(emotionIndex);
            }
        }
    }
}
