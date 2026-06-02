using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Attacker), typeof(Patrolman), typeof(Healther))]

public class Enemy : MonoBehaviour
{
    [SerializeField] private string Name = "Враг";
    [SerializeField] private float _detectionRange = 5f;
    [SerializeField] private float _chaseSpeed = 3f;

    [SerializeField] private Transform _target;

    private Patrolman _patrolman;
    private Rigidbody2D _rigidbody;
    private Attacker _attacker;
    private Healther _healther;

    public string EnemyName => Name;

    private void Start()
    {
        _attacker = GetComponent<Attacker>();
        _patrolman = GetComponent<Patrolman>();
        _rigidbody = GetComponent<Rigidbody2D>();
        _healther = GetComponent<Healther>();

        _healther.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        if (_healther != null)
            _healther.OnDeath -= HandleDeath;
    }

    private void Update()
    {
        if (_target == null || _healther.Health <= 0) return;

        ChaseTarget();
    }

    private void ChaseTarget()
    {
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
        if (_healther.Health <= 0) return;

        if (collision.gameObject.TryGetComponent(out Healther targetHealther))
        {
            if (targetHealther != _healther)
            {
                _attacker.Attack(targetHealther);
                Debug.Log($"{Name} атаковал {targetHealther.name}");
            }
        }
    }

    private void HandleDeath()
    {
        Debug.Log($"{Name} погиб!");
        _patrolman.enabled = false;
        _rigidbody.linearVelocity = Vector2.zero;
        Destroy(gameObject);
    }
}