
using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    public long Balance { get; private set; }

    public event Action OnBalanceChanged;

    public void AddMoney(long amount)
    {
        if (amount <= 0)
            return;

        Balance += amount;

        OnBalanceChanged?.Invoke();
    }

    public bool TrySpendMoney(long amount)
    {
        if (amount <= 0 || amount > Balance)
            return false;

        Balance -= amount;

        OnBalanceChanged?.Invoke();

        return true;
    }
}
