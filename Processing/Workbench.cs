using UnityEngine;

public class Workbench : MonoBehaviour
{
    [SerializeField] private ProcessingRecipe recipe;

    public ProcessingRecipe Recipe => recipe;
}