
using System;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int LogCount { get; private set; }

    public event Action OnInventoryChanged;

    public void AddLogs(int amount)
    {
        if (amount <= 0)
            return;

        LogCount += amount;

        OnInventoryChanged?.Invoke();
    }

    public bool TryRemoveLogs(int amount)
    {
        if (amount <= 0 || amount > LogCount)
            return false;

        LogCount -= amount;

        OnInventoryChanged?.Invoke();

        return true;
    }
}
