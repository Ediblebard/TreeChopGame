using UnityEngine;

[CreateAssetMenu(
    fileName = "NewItem",
    menuName = "Tree Chop/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite icon;
    [SerializeField, Min(0)] private int sellPrice;

    public string ItemName => itemName;
    public Sprite Icon => icon;
    public int SellPrice => sellPrice;
}