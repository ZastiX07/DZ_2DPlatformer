using System;
using UnityEngine;

public class Coin : MonoBehaviour
{
    [SerializeField] private float _value = 1f;

    public event Action<Coin> Collected;
    public float Value => _value;

    public void Collect()
    {
        Collected?.Invoke(this);
        gameObject.SetActive(false);
    }
}