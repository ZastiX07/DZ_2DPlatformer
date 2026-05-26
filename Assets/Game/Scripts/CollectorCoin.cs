using UnityEngine;

public class CollectorCoin : MonoBehaviour
{
    public float Wallet { get; private set; } = 0f;

    public void AddCoins(float amount)
    {
        Wallet += amount;
        Debug.Log($"Кошелёк: {Wallet}$");
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.TryGetComponent(out Coin coin))
        {
            coin.Collect(this);
        }
    }
}