using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Универсальный интерактивный объект на сцене
/// </summary>
public class InteractableObject : MonoBehaviour
{
    [Header("Основная информация")]
    [field: SerializeField] public string Id;

    [Header("Зона взаимодействия")]
    [Tooltip("Опциональный Collider2D (Trigger). Если задан, взаимодействие срабатывает при входе в эту зону.")]
    [field: SerializeField] public Collider2D InteractionZone;

    [Header("Условия видимости на сцене")]
    [field: SerializeField] public bool AvailableDuringDay = true;
    [field: SerializeField] public bool AvailableAtNight = true;
    [field: SerializeField] public string RequiredFlagId;
    [field: SerializeField] public bool RequiredFlagValue = true;
    [field: SerializeField] public string HiddenWhenFlagTrueId;

    [Header("События взаимодействия")]
    [field: SerializeField] public UnityEvent OnInteracted = new UnityEvent();

    private void Reset()
    {
        // Автоматически подхватит триггер-коллайдер при добавлении скрипта
        foreach (Collider2D col in GetComponents<Collider2D>())
        {
            if (col.isTrigger)
            {
                InteractionZone = col;
                break;
            }
        }
    }

    public bool IsAvailableForPeriod(TimePeriod period)
    {
        return period == TimePeriod.Day ? AvailableDuringDay : AvailableAtNight;
    }

    /// <summary>
    /// Возвращает расстояние от точки до зоны триггера (0, если игрок внутри) или до центра объекта.
    /// </summary>
    public float GetDistanceTo(Vector2 point)
    {
        if (InteractionZone != null && InteractionZone.enabled)
        {
            Vector2 closest = InteractionZone.ClosestPoint(point);
            return Vector2.Distance(point, closest);
        }

        return Vector2.Distance(point, transform.position);
    }

    public bool TryInteract()
    {
        if (!isActiveAndEnabled) return false;
        OnInteracted?.Invoke();
        return true;
    }
}
