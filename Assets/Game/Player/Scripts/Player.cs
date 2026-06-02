using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Fighter))]
public class Player : MonoBehaviour
{
    [SerializeField] private string _playerName = "Игрок";
    public Rigidbody2D Rigidbody { get; private set; }

    private Fighter _fighter;
    public string Name => _playerName;

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        _fighter = GetComponent<Fighter>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Fighter fighter))
        {
            if (fighter != _fighter)
            {
                _fighter.Attack(fighter);

                Debug.Log($"{_playerName} атаковал {fighter.name}");
            }
        }

        if (collision.gameObject.TryGetComponent(out HealthBox healthBox))
        {
            _fighter.Heal(healthBox.Value);

            healthBox.Collect();

            Debug.Log($"{_playerName} подобрал аптечку");
        }
    }
}