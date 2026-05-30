using UnityEngine;

public class Patrolman : MonoBehaviour
{
    [SerializeField] private Flipper _flipper;
    [SerializeField] private Rigidbody2D _rigidbody2D;
    [SerializeField] private float _radiusX = 3f;
    [SerializeField] private float _radiusY = 3f;
    [SerializeField] private float _speed = 2f;

    private Vector2 _startPosition;
    private int _direction = 1;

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
        _rigidbody2D.linearVelocity = new Vector2(_direction * _speed, _rigidbody2D.linearVelocity.y);
        
        _flipper.Flip(_direction);

        float currentX = transform.position.x;
        float rightBorder = _startPosition.x + _radiusX;
        float leftBorder = _startPosition.x - _radiusX;

        if (_direction == 1 && currentX >= rightBorder)
        {
            _direction = -1;
        }
        else if (_direction == -1 && currentX <= leftBorder)
        {
            _direction = 1;
        }
    }
}