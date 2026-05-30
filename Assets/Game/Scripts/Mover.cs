using UnityEditor.Tilemaps;
using UnityEngine;

public class Mover : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;
    [SerializeField] private InputerPlayerMove _inputerPlayerMove;
    [SerializeField] private PlayerAnimation _playerAnimation;
    [SerializeField] private Rigidbody2D _rigidbody;
    [SerializeField] private GameObject _groundChecker;
    [SerializeField] private LayerMask _ground;

    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _jumpheight = 3f;
    [SerializeField] private float _checkRadius = 0.3f;

    private void OnEnable()
    {
        _inputerPlayerMove.OnMove += Move;
        _inputerPlayerMove.OnJump += Jump;
    }

    private void OnDisable()
    {
        _inputerPlayerMove.OnMove -= Move;
        _inputerPlayerMove.OnJump -= Jump;
    }

    public float Speed => _speed;

    public void Move(Vector2 direction)
    {
        _rigidbody.linearVelocity = direction * _speed;
        _playerAnimation.PlayMove();

        Flip(direction.x);
    }

    public void Jump()
    {
        if (IsGrounded() == true)
        {
            _rigidbody.linearVelocity = new Vector2(_rigidbody.linearVelocity.x, _jumpheight);
            _playerAnimation.PlayJump();
        }
       
    }

    private bool IsGrounded()
    {
        Collider2D hit = Physics2D.OverlapCircle(_groundChecker.transform.position, _checkRadius, _ground);

        return hit != null;
    }

    private void Flip(float direction)
    {
        if (direction != 0)
        {
            _spriteRenderer.flipX = direction < 0;
        }
    }
}