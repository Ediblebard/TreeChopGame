
using UnityEngine;

public class Log : MonoBehaviour
{
    [SerializeField, Min(1)] private int logAmount = 1;

    private bool isCollected;

    public void Collect(PlayerInventory inventory)
    {
        if (isCollected || inventory == null)
            return;

        isCollected = true;

        inventory.AddLogs(logAmount);

        Debug.Log($"Collected {logAmount} log(s).");

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}
