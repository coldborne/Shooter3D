using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour
{
    public event Action LeftMouseButtonPressed;

    private void Update()
    {
        Pointer pointer = Pointer.current;

        if (pointer == null)
        {
            return;
        }

        Vector2 position = pointer.position.ReadValue();

        if (pointer.press.wasPressedThisFrame)
        {
            LeftMouseButtonPressed?.Invoke();
        }
    }
}
