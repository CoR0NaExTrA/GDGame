using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class InteractionSystem : MonoBehaviour
{
    [SerializeField] private float interactionDistance = 2.25f;
    [SerializeField] private UnityEvent<InteractableObject> onTargetChanged = new UnityEvent<InteractableObject>();

    private PlayerMovement movement;
    private bool modalLocked;

    public InteractableObject CurrentTarget { get; private set; }
    public UnityEvent<InteractableObject> OnTargetChanged => onTargetChanged;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (modalLocked) return;

        FindNearestTarget();

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame &&
            CurrentTarget != null &&
            CurrentTarget.isActiveAndEnabled)
        {
            CurrentTarget.TryInteract();
        }
    }

    /// <summary>
    /// Вызывается из UI/диалогов, чтобы заблокировать движение и повторные нажатия E.
    /// </summary>
    public void SetModalLock(bool value)
    {
        modalLocked = value;
        if (modalLocked) SetCurrentTarget(null);
        if (movement != null) movement.enabled = !modalLocked;
    }

    private void FindNearestTarget()
    {
        InteractableObject bestTarget = null;
        float bestDistance = interactionDistance;

        InteractableObject[] objects = FindObjectsByType<InteractableObject>();
        foreach (InteractableObject candidate in objects)
        {
            if (candidate == null || !candidate.isActiveAndEnabled) continue;

            float distance = Vector2.Distance(transform.position, candidate.transform.position);
            if (distance > bestDistance) continue;

            bestDistance = distance;
            bestTarget = candidate;
        }

        SetCurrentTarget(bestTarget);
    }

    private void SetCurrentTarget(InteractableObject newTarget)
    {
        if (CurrentTarget == newTarget) return;
        CurrentTarget = newTarget;
        onTargetChanged?.Invoke(CurrentTarget);
    }
}
