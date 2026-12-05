using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovement))]
public class InteractionSystem : MonoBehaviour
{
    [field: SerializeField] private float InteractionDistance = 2.25f;
    [field: SerializeField] private UnityEvent<InteractableObject> OnTargetChanged = new UnityEvent<InteractableObject>();

    private PlayerMovement movement;
    private bool modalLocked;

    public InteractableObject CurrentTarget { get; private set; }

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
    /// Убрать отсюда
    /// FindObjectsByType<InteractableObject>(FindObjectsSortMode.None); поправить на свежий код
    public void SetModalLock(bool value)
    {
        modalLocked = value;
        if (modalLocked) SetCurrentTarget(null);
        if (movement != null) movement.enabled = !modalLocked;
    }

    private void FindNearestTarget()
    {
        InteractableObject bestTarget = null;
        float bestDistance = InteractionDistance;

        InteractableObject[] objects = FindObjectsByType<InteractableObject>(FindObjectsSortMode.None);
        foreach (InteractableObject candidate in objects)
        {
            if (candidate == null || !candidate.isActiveAndEnabled) continue;

            float distance = candidate.GetDistanceTo(transform.position);
            bool isInsideZone = candidate.InteractionZone != null && distance <= 0.001f;

            if (candidate.InteractionZone != null && !isInsideZone) continue;
            if (!isInsideZone && distance > bestDistance) continue;

            bestDistance = distance;
            bestTarget = candidate;
        }

        SetCurrentTarget(bestTarget);
    }


    private void SetCurrentTarget(InteractableObject newTarget)
    {
        if (CurrentTarget == newTarget) return;
        CurrentTarget = newTarget;
        OnTargetChanged?.Invoke(CurrentTarget);
    }
}
