
using UnityEngine;

public class SellingStation : MonoBehaviour
{
    [SerializeField, Min(1)] private int pricePerLog = 5;

    public void SellAll(
        PlayerInventory inventory,
        PlayerWallet wallet)
    {
        if (inventory == null || wallet == null)
            return;

        int logsToSell = inventory.LogCount;

        if (logsToSell == 0)
        {
            Debug.Log("No logs to sell!");
            return;
        }

        long earnings = (long)logsToSell * pricePerLog;

        if (inventory.TryRemoveLogs(logsToSell))
        {
            wallet.AddMoney(earnings);

            Debug.Log(
                $"Sold {logsToSell} log(s) for ${earnings:N0}!"
            );
        }
    }
}
