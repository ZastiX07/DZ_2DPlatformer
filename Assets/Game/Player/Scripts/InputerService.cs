using System;
using UnityEngine;

public class InputerService : MonoBehaviour
{
    private const KeyCode MoveLeftKey = KeyCode.A;
    private const KeyCode MoveRightKey = KeyCode.D;
    private const KeyCode JumpKey = KeyCode.Space;

    public event Action<Vector2> OnMove;
    public event Action OnJump;

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetKey(MoveLeftKey))
            OnMove?.Invoke(Vector2.left);

        if (Input.GetKey(MoveRightKey))
            OnMove?.Invoke(Vector2.right);

        if (Input.GetKeyDown(JumpKey))
            OnJump?.Invoke();
    }
}