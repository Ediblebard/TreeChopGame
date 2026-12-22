
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(1000)]
public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Camera playerCamera;

    [Header("Interaction Settings")]
    [SerializeField] private float interactionRange = 4f;
    [SerializeField] private int chopDamage = 1;

    private void LateUpdate()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
            return;

        if (Mouse.current == null || playerCamera == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Interact();
        }
    }

    private void Interact()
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

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            interactionRange,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            Tree tree = hit.collider.GetComponentInParent<Tree>();

            if (tree != null)
            {
                tree.Chop(chopDamage);
            }
        }
    }
}
