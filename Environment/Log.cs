using UnityEngine;

public class Log : MonoBehaviour
{
    [SerializeField] private ItemDefinition item;
    [SerializeField, Min(1)] private int logAmount = 1;

    private bool isCollected;

    public void Collect(PlayerInventory inventory)
    {
        if (isCollected || inventory == null)
            return;

        isCollected = true;

        if (!inventory.TryAdd(item, logAmount))
        {
            isCollected = false;
            return;
        }

        Debug.Log($"Collected {logAmount} {item.ItemName}(s).");

        gameObject.SetActive(false);
        Destroy(gameObject);
    }
}