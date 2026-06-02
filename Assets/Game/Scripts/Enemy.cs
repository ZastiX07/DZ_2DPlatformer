using UnityEngine;
[RequireComponent(typeof(Fighter))]

public class Enemy : MonoBehaviour
{
    [SerializeField] private string _enemyName = "Враг";
    [SerializeField] private float _detectionRange = 5f;
    [SerializeField] private float _chaseSpeed = 3f;

    [SerializeField] private Transform _target;

    private Patrolman _patrolman;
    private Rigidbody2D _rigidbody;
    private Fighter _fighter;

    public string EnemyName => _enemyName;

    private void Start()
    {
        _patrolman = GetComponent<Patrolman>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _fighter = GetComponent<Fighter>();
    }

    private void Update()
    {
        if (_target == null) return;

        float distance = Vector2.Distance(transform.position, _target.position);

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
            Debug.Log($"{_enemyName} атаковал {player.PlayerName}");
        }
    }
}