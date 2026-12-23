
using UnityEngine;
using TMPro;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerWallet wallet;

    [Header("UI References")]
    [SerializeField] private TMP_Text logCountText;
    [SerializeField] private TMP_Text moneyText;

    private void OnEnable()
    {
        if (inventory == null || wallet == null ||
            logCountText == null || moneyText == null)
        {
            Debug.LogError("PlayerHUD references are missing!", this);
            enabled = false;
            return;
        }

        inventory.OnInventoryChanged += RefreshHUD;
        wallet.OnBalanceChanged += RefreshHUD;

        RefreshHUD();
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= RefreshHUD;

        if (wallet != null)
            wallet.OnBalanceChanged -= RefreshHUD;
    }

    private void RefreshHUD()
    {
        logCountText.text = $"Logs: {inventory.LogCount:N0}";
        moneyText.text = $"$ {wallet.Balance:N0}";
    }
}
