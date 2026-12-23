using UnityEngine;

public class SellingStation : MonoBehaviour
{
    [SerializeField] private ItemDefinition[] acceptedItems;

    public void SellAll(
        PlayerInventory inventory,
        PlayerWallet wallet)
    {
        if (inventory == null || wallet == null)
            return;

        long totalEarnings = 0;

        foreach (ItemDefinition item in acceptedItems)
        {
            if (item == null || item.SellPrice <= 0)
                continue;

            int quantity = inventory.GetCount(item);

            if (quantity <= 0)
                continue;

            if (inventory.TryRemove(item, quantity))
            {
                long earnings = (long)quantity * item.SellPrice;
                totalEarnings += earnings;

                Debug.Log(
                    $"Sold {quantity} {item.ItemName}(s) " +
                    $"for ${earnings:N0}!"
                );
            }
        }

        if (totalEarnings > 0)
        {
            wallet.AddMoney(totalEarnings);
        }
        else
        {
            Debug.Log("No accepted items to sell!");
        }
    }
}