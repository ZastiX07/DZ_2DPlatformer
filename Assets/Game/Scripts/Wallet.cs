using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Wallet : MonoBehaviour
{
    private List<Coin> _coins = new List<Coin>();
    public int CoinsCount => _coins.Count;
    public string Name { get; private set; } = "Кошелёк";

    public void GetCountCoins(int count)
    {
        count = CoinsCount;
    }

    public void GetCoin(Coin coin)
    {
        coin.Collect();
        _coins.Add(coin);
    }
}