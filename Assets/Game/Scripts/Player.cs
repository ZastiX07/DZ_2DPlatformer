using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Fighter))]
public class Player : MonoBehaviour
{
    [SerializeField] private string _playerName = "Игрок";

    private Fighter _fighter;
    private Rigidbody2D _rigidbody;

    public string PlayerName => _playerName;
    public Rigidbody2D Rigidbody => _rigidbody;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _fighter = GetComponent<Fighter>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Enemy enemy))
        {
            _fighter.Attack(enemy.GetComponent<Fighter>());
            Debug.Log($"{_playerName} атаковал {enemy.name}");
        }

        if (collision.gameObject.TryGetComponent(out HealthBox healthBox))
        {
            healthBox.Collect(_fighter);
            Debug.Log($"{_playerName} подобрал аптечку");
        }
    }
}