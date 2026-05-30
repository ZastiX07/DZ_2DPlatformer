using Microsoft.Win32.SafeHandles;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class CollectorCoin : MonoBehaviour
{
    [SerializeField] private Wallet _wallet;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.TryGetComponent(out Coin coin))
        {
            _wallet.GetCoin(coin);
        }
    }
}

