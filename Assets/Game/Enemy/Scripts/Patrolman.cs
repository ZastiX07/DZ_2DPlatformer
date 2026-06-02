using UnityEngine;

public class Patrolman : MonoBehaviour
{
    [SerializeField] private float _radius = 3f;
    [SerializeField] private float _speed = 2f;

    private Vector2 _startPosition;
    private int _direction = 1;
    private Rigidbody2D _rigidbody;

    private void Start()
    {
        _startPosition = transform.position;
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        _rigidbody.linearVelocity = new Vector2(_direction * _speed, 0);

        transform.localScale = new Vector3(_direction, 1, 1);

        if (transform.position.x > _startPosition.x + _radius)
            _direction = -1;
        else if (transform.position.x < _startPosition.x - _radius)
            _direction = 1;
    }
}