using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Attacker), typeof(Healther))]
public class Player : MonoBehaviour
{
    [SerializeField] private string _playerName = "Игрок";

    public Rigidbody2D Rigidbody { get; private set; }

    private Attacker _attacker;
    private Healther _healther;

    public string Name => _playerName;

    private void Awake()
    {
        Rigidbody = GetComponent<Rigidbody2D>();
        _attacker = GetComponent<Attacker>();
        _healther = GetComponent<Healther>();

        _healther.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        if (_healther != null)
            _healther.OnDeath -= HandleDeath;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Healther targetHealther))
        {
            if (targetHealther != _healther)
            {
                _attacker.Attack(targetHealther);
                Debug.Log($"{_playerName} атаковал {targetHealther.name}");
            }
        }

        if (collision.gameObject.TryGetComponent(out HealthBox healthBox))
        {
            _healther.Heal(healthBox.Value);
            healthBox.Collect();
            Debug.Log($"{_playerName} подобрал аптечку. Здоровье: {_healther.Health}");
        }
    }

    private void HandleDeath()
    {
        Debug.Log($"{_playerName} погиб!");
        Rigidbody.simulated = false;
    }
}