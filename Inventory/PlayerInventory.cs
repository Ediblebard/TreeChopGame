using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    private readonly Dictionary<ItemDefinition, int> items = new();

    public event Action OnInventoryChanged;

    public int GetCount(ItemDefinition item)
    {
        if (item == null)
            return 0;

        return items.TryGetValue(item, out int count)
            ? count
            : 0;
    }

    public bool TryAdd(ItemDefinition item, int amount)
    {
        if (item == null || amount <= 0)
            return false;

        long newCount = (long)GetCount(item) + amount;

        if (newCount > int.MaxValue)
            return false;

        items[item] = (int)newCount;

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TryRemove(ItemDefinition item, int amount)
    {
        if (item == null || amount <= 0)
            return false;

        int currentCount = GetCount(item);

        if (currentCount < amount)
            return false;

        SetCount(item, currentCount - amount);

        OnInventoryChanged?.Invoke();
        return true;
    }

    public bool TryProcess(ProcessingRecipe recipe, int batches)
    {
        if (recipe == null || !recipe.IsValid || batches <= 0)
            return false;

        long required = (long)recipe.InputAmount * batches;
        long produced = (long)recipe.OutputAmount * batches;

        int inputCount = GetCount(recipe.InputItem);
        int outputCount = GetCount(recipe.OutputItem);

        if (inputCount < required)
            return false;

        if ((long)outputCount + produced > int.MaxValue)
            return false;

        SetCount(
            recipe.InputItem,
            inputCount - (int)required
        );

        SetCount(
            recipe.OutputItem,
            outputCount + (int)produced
        );

        OnInventoryChanged?.Invoke();
        return true;
    }

    private void SetCount(ItemDefinition item, int amount)
    {
        if (amount == 0)
            items.Remove(item);
        else
            items[item] = amount;
    }
}