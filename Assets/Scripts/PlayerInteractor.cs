using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private float interactRadius = 1.5f;
    [SerializeField] private LayerMask interactableLayer;

    private PlayerControls controls;
    private IInteractable currentTarget;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Player.Enable();
        controls.Player.Interact.performed += OnInteractPressed;
    }

    private void OnDisable()
    {
        controls.Player.Interact.performed -= OnInteractPressed;
        controls.Player.Disable();
    }

    private void Update()
    {
        currentTarget = FindNearestInteractable();

        // For now, just log the prompt. We'll wire this to on-screen UI next.
        if (currentTarget != null)
        {
            Debug.Log($"Nearby: {currentTarget.GetPrompt()}");
        }
    }

    private IInteractable FindNearestInteractable()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, interactRadius, interactableLayer);
        IInteractable nearest = null;
        float nearestDist = float.MaxValue;

        foreach (Collider hit in hits)
        {
            IInteractable interactable = hit.GetComponent<IInteractable>();
            if (interactable == null) continue;

            float dist = Vector3.Distance(transform.position, hit.transform.position);
            if (dist < nearestDist)
            {
                nearestDist = dist;
                nearest = interactable;
            }
        }

        return nearest;
    }

    private void OnInteractPressed(InputAction.CallbackContext context)
    {
        currentTarget?.Interact();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactRadius);
    }
}
