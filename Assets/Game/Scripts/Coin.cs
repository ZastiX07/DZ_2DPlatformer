using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    public event Action<Coin> OnCollect;

    [SerializeField] private float _value = 1f;

    public float Value => _value;

    public void Collect(CollectorCoin collector)
    {
        collector.AddCoins(_value);
        OnCollect?.Invoke(this);
        gameObject.SetActive(false);
    }
}