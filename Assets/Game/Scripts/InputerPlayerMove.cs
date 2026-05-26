using UnityEngine;

public class InputerPlayerMove : MonoBehaviour
{
    [SerializeField] private Mover _moverPlayer;

    private void Update()
    {
        InputKey();
    }

    private void InputKey()
    {
        if (Input.GetKey(KeyCode.A))
            _moverPlayer.Move(Vector2.left);

        if (Input.GetKey(KeyCode.D))
            _moverPlayer.Move(Vector2.right);

        if (Input.GetKey(KeyCode.Space) && _moverPlayer.IsGrounded())
            _moverPlayer.Jump();
    }
}