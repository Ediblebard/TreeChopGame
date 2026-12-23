using UnityEngine;

[CreateAssetMenu(
    fileName = "NewRecipe",
    menuName = "Tree Chop/Processing Recipe")]
public class ProcessingRecipe : ScriptableObject
{
    [SerializeField] private ItemDefinition inputItem;
    [SerializeField, Min(1)] private int inputAmount = 1;

    [SerializeField] private ItemDefinition outputItem;
    [SerializeField, Min(1)] private int outputAmount = 4;

    public ItemDefinition InputItem => inputItem;
    public int InputAmount => inputAmount;

    public ItemDefinition OutputItem => outputItem;
    public int OutputAmount => outputAmount;

    public bool IsValid =>
        inputItem != null &&
        outputItem != null &&
        inputItem != outputItem &&
        inputAmount > 0 &&
        outputAmount > 0;
}