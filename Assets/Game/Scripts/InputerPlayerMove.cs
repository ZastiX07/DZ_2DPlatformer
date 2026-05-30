using System;
using UnityEngine;

public class InputerPlayerMove : MonoBehaviour
{
    public event Action<Vector2> OnMove;
    public event Action OnJump;

    private void Update()
    {
        InputKey();
    }

    private void InputKey()
    {
        if (Input.GetKey(KeyCode.A))
            OnMove?.Invoke(Vector2.left);

        if (Input.GetKey(KeyCode.D))
            OnMove?.Invoke(Vector2.right);

        if (Input.GetKeyDown(KeyCode.Space))
            OnJump?.Invoke();
    }
}