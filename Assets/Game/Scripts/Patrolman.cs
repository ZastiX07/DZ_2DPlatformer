using UnityEngine;

public class Patrolman : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _radiusX = 3f;
    [SerializeField] private float _radiusY = 3f;
    [SerializeField] private float _speed = 2f;

    private Vector2 _startPosition;
    private bool _movingRight = true;

    private void Awake()
    {
        _startPosition = transform.position;
    }

    private void FixedUpdate()
    {
        Patrol();
    }

    private void Patrol()
    {

        if (_movingRight)
        {
            _rigidbody2D.linearVelocity = Vector2.right * _speed;
        }
        else
        {
            _rigidbody2D.linearVelocity = Vector2.left * _speed;
        }

        float currentX = transform.position.x;
        float rightBorder = _startPosition.x + _radiusX;
        float leftBorder = _startPosition.x - _radiusX;

        if (_movingRight && currentX >= rightBorder)
        {
            _movingRight = false;
        }
        else if (!_movingRight && currentX <= leftBorder)
        {
            _movingRight = true;
        }
    }
}