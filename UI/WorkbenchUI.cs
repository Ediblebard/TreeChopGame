using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WorkbenchUI : MonoBehaviour
{
    [Header("Player References")]
    [SerializeField] private PlayerInventory inventory;
    [SerializeField] private FirstPersonController movementController;

    [Header("UI References")]
    [SerializeField] private GameObject workbenchPanel;
    [SerializeField] private GameObject crosshair;

    [SerializeField] private TMP_Text inventoryText;
    [SerializeField] private TMP_Text recipeText;

    [SerializeField] private Button processOneButton;
    [SerializeField] private Button processAllButton;

    private ProcessingRecipe activeRecipe;
    private bool movementWasEnabled;
    private int closedFrame = -1;

    public bool IsOpen { get; private set; }

    public bool BlocksWorldInput =>
        IsOpen || Time.frameCount == closedFrame;

    private void Awake()
    {
        if (workbenchPanel != null)
            workbenchPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged += Refresh;
    }

    private void OnDisable()
    {
        if (inventory != null)
            inventory.OnInventoryChanged -= Refresh;
    }

    public void Open(ProcessingRecipe recipe)
    {
        if (IsOpen || recipe == null || !recipe.IsValid)
            return;

        if (inventory == null ||
            movementController == null ||
            workbenchPanel == null ||
            inventoryText == null ||
            recipeText == null ||
            processOneButton == null ||
            processAllButton == null)
        {
            Debug.LogError("Workbench UI references are missing!");
            return;
        }

        activeRecipe = recipe;
        IsOpen = true;

        movementWasEnabled = movementController.enabled;
        movementController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (crosshair != null)
            crosshair.SetActive(false);

        workbenchPanel.SetActive(true);

        Refresh();
    }

    public void Close()
    {
        if (!IsOpen)
            return;

        IsOpen = false;
        closedFrame = Time.frameCount;
        activeRecipe = null;

        workbenchPanel.SetActive(false);

        movementController.enabled = movementWasEnabled;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (crosshair != null)
            crosshair.SetActive(true);
    }

    public void ProcessOne()
    {
        Process(1);
    }

    public void ProcessAll()
    {
        Process(GetMaxBatches());
    }

    private void Process(int batches)
    {
        if (!IsOpen || activeRecipe == null || batches <= 0)
            return;

        if (inventory.TryProcess(activeRecipe, batches))
        {
            Debug.Log(
                $"Processed {activeRecipe.InputAmount * batches} " +
                $"{activeRecipe.InputItem.ItemName}(s) into " +
                $"{activeRecipe.OutputAmount * batches} " +
                $"{activeRecipe.OutputItem.ItemName}(s)!"
            );
        }
    }

    private int GetMaxBatches()
    {
        if (activeRecipe == null || !activeRecipe.IsValid)
            return 0;

        int inputCount =
            inventory.GetCount(activeRecipe.InputItem);

        int outputCount =
            inventory.GetCount(activeRecipe.OutputItem);

        int availableBatches =
            inputCount / activeRecipe.InputAmount;

        int outputCapacity =
            (int.MaxValue - outputCount) / activeRecipe.OutputAmount;

        return Mathf.Min(availableBatches, outputCapacity);
    }

    private void Refresh()
    {
        if (!IsOpen || activeRecipe == null)
            return;

        int inputCount =
            inventory.GetCount(activeRecipe.InputItem);

        int outputCount =
            inventory.GetCount(activeRecipe.OutputItem);

        inventoryText.text =
            $"{activeRecipe.InputItem.ItemName}: {inputCount:N0}\n" +
            $"{activeRecipe.OutputItem.ItemName}: {outputCount:N0}";

        recipeText.text =
            $"{activeRecipe.InputAmount} " +
            $"{activeRecipe.InputItem.ItemName} → " +
            $"{activeRecipe.OutputAmount} " +
            $"{activeRecipe.OutputItem.ItemName}(s)";

        bool canProcess = GetMaxBatches() > 0;

        processOneButton.interactable = canProcess;
        processAllButton.interactable = canProcess;
    }
}