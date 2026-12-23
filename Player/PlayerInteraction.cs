
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(PlayerInventory), typeof(PlayerWallet))]
public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 4f;
    [SerializeField] private int chopDamage = 1;

    private PlayerInventory inventory;
    private PlayerWallet wallet;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        wallet = GetComponent<PlayerWallet>();
    }

    private void LateUpdate()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (playerCamera == null)
            return;

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Chop();
        }
        else if (Keyboard.current != null &&
                 Keyboard.current.eKey.wasPressedThisFrame)
        {
            Interact();
        }
    }

    private bool TryGetHit(out RaycastHit hit)
    {
        Ray ray = playerCamera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Debug.DrawRay(
            ray.origin,
            ray.direction * interactionRange,
            Color.red,
            1f
        );

        return Physics.Raycast(
            ray,
            out hit,
            interactionRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );
    }

    private void Chop()
    {
        if (!TryGetHit(out RaycastHit hit))
            return;

        Tree tree = hit.collider.GetComponentInParent<Tree>();

        if (tree != null)
        {
            tree.Chop(chopDamage);
        }
    }

    private void Interact()
    {
        if (!TryGetHit(out RaycastHit hit))
            return;

        Log log = hit.collider.GetComponentInParent<Log>();

        if (log != null)
        {
            log.Collect(inventory);
            return;
        }

        SellingStation station =
            hit.collider.GetComponentInParent<SellingStation>();

        if (station != null)
        {
            station.SellAll(inventory, wallet);
        }
    }
}
