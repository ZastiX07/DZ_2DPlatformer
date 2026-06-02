using UnityEngine;

public class Fighter : MonoBehaviour
{
    [SerializeField] private float _damage = 10f;
    [SerializeField] private float _health = 100f;
    [SerializeField] private float _maxHealth = 100f;

    public float Damage => _damage;
    public float Health => _health;

    public void Attack(Fighter target)
    {
        if (target != null)
            target.TakeDamage(_damage);
    }

    public void TakeDamage(float damage)
    {
        _health -= damage;

        if (_health <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Heal(float amount)
    {
        _health += amount;

        if (_health > _maxHealth)
            _health = _maxHealth;

        Debug.Log($"{name} вылечился. Здоровье: {_health}");
    }
}