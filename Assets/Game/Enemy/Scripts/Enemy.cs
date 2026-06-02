using UnityEngine;
[RequireComponent(typeof(Fighter), typeof(Patrolman), typeof(Rigidbody2D))]

public class Enemy : MonoBehaviour
{
    [SerializeField] private string Name = "Враг";
    [SerializeField] private float _detectionRange = 5f;
    [SerializeField] private float _chaseSpeed = 3f;

    [SerializeField] private Transform _target;

    private Patrolman _patrolman;
    private Rigidbody2D _rigidbody;
    private Fighter _fighter;

    public string EnemyName => Name;

    private void Start()
    {
        _fighter = GetComponent<Fighter>();
        _patrolman = GetComponent<Patrolman>();
        _rigidbody = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (_target == null) return;

        float distance = (transform.position - _target.position).sqrMagnitude;

        if (distance <= _detectionRange)
        {
            _patrolman.enabled = false;

            Vector2 direction = (_target.position - transform.position).normalized;
            _rigidbody.linearVelocity = new Vector2(direction.x * _chaseSpeed, _rigidbody.linearVelocity.y);

            if (_target.position.x > transform.position.x)
                transform.localScale = new Vector3(1, 1, 1);
            else
                transform.localScale = new Vector3(-1, 1, 1);
        }
        else
        {
            _patrolman.enabled = true;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Player player))
        {
            _fighter.Attack(player.GetComponent<Fighter>());
            Debug.Log($"{Name} атаковал {player.Name}");
        }

        if (collision.gameObject.TryGetComponent(out Fighter fighter))
        {
            if (fighter != _fighter)
            {
                _fighter.Attack(fighter);
                Debug.Log($"{Name} атаковал {fighter.name}");
            }
        }
    }
}