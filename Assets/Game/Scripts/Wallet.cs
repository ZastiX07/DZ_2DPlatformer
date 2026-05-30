using UnityEngine;
using System.Collections.Generic;

public class Wallet : MonoBehaviour
{
    private List<Coin> _coins = new List<Coin>();
    public string Name { get; private set; } = "Кошелёк";
    public int CoinsCount => _coins.Count;

    public event System.Action OnCoinsChanged;

    public void AddCoin(Coin coin)
    {
        coin.Collect();
        _coins.Add(coin);

        OnCoinsChanged?.Invoke();
    }
}