using System.Collections.Generic;
using UnityEngine;

public class CoinPool : MonoBehaviour
{
    [SerializeField] private Coin _coinPrefab;
    [SerializeField] private int _size;

    private Queue<Coin> _pool = new Queue<Coin>();

    private void Awake()
    {
        for (int i = 0; i < _size; i++)
            Create();
    }

    private Coin Create()
    {
        Coin coin = Instantiate(_coinPrefab, transform);

        coin.gameObject.SetActive(false);

        _pool.Enqueue(coin);

        return coin;
    }

    public Coin Get(Vector3 position, Quaternion rotation)
    {
        Coin coin = _pool.Count > 0 ? _pool.Dequeue() : Create();

        coin.transform.position = position;
        coin.transform.rotation = rotation;
        coin.gameObject.SetActive(true);

        coin.Collected += Return;

        return coin;
    }

    public void Return(Coin coin)
    {
        coin.Collected -= Return;

        coin.gameObject.SetActive(false);
        _pool.Enqueue(coin);
    }
}