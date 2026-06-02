using TMPro;
using UnityEngine;

public class WalletView : MonoBehaviour
{
    [SerializeField] private Wallet _wallet;
    [SerializeField] private TextMeshProUGUI _text;

    private void Start()
    {
        WalletInfo();
        
        _wallet.OnCoinsChanged += WalletInfo;
    }

    private void OnDisable()
    {
        _wallet.OnCoinsChanged -= WalletInfo;
    }

    private void WalletInfo()
    {
        _text.text = $"{_wallet.Name}: {_wallet.CoinsCount}";
    }
}