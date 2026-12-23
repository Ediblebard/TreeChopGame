using TMPro;
using UnityEngine;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private PlayerWallet wallet;

    [Header("Item Definitions")]
    [SerializeField] private ItemDefinition logItem;
    [SerializeField] private ItemDefinition plankItem;

    [Header("UI References")]
    [SerializeField] private TMP_Text logCountText;
    [SerializeField] private TMP_Text plankCountText;
    [SerializeField] private TMP_Text moneyText;

    private void OnEnable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged += RefreshHUD;

        if (wallet != null)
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
        if (inventory == null || wallet == null)
            return;

        logCountText.text =
            $"Logs: {inventory.GetCount(logItem):N0}";

        plankCountText.text =
            $"Planks: {inventory.GetCount(plankItem):N0}";

        moneyText.text = $"$ {wallet.Balance:N0}";
    }
}