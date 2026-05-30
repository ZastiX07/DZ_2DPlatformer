using UnityEngine;

public class Patrolman : MonoBehaviour
{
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

        Flip();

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

    private void Flip()
    {
        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * _direction;
        transform.localScale = scale;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 startPos = Application.isPlaying ? _startPosition : (Vector2)transform.position;
        Vector2 size = new Vector2(_radiusX * 2, _radiusY * 2);
        Gizmos.DrawWireCube(startPos, size);
    }
}