using System;
using UnityEngine;

public class Healther : MonoBehaviour
{
    [SerializeField] private float _health = 100f;
    [SerializeField] private float _maxHealth = 100f;

    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    public float Health => _health;

    public void TakeDamage(float damage)
    {
        _health = Mathf.Max(0, _health - damage);

        OnHealthChanged?.Invoke(_health, _maxHealth);

        if (_health <= 0)
            OnDeath?.Invoke();
    }

    public void Heal(float amount)
    {
        _health = Mathf.Min(_maxHealth, _health + amount);

        OnHealthChanged?.Invoke(_health, _maxHealth);

        Debug.Log($"{name} вылечился. Здоровье: {_health}");
    }
}