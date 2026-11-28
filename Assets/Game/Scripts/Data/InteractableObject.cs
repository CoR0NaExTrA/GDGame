using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Универсальный интерактивный объект на сцене
/// </summary>
public class InteractableObject : MonoBehaviour
{
    [Header("Основная информация")]
    [SerializeField] private string id;
    [SerializeField] private string displayName;

    [Header("Условия видимости на сцене")]
    [SerializeField] private bool availableDuringDay = true;
    [SerializeField] private bool availableAtNight = true;
    [SerializeField] private string requiredFlagId;
    [SerializeField] private bool requiredFlagValue = true;
    [SerializeField] private string hiddenWhenFlagTrueId;

    [Header("События взаимодействия")]
    [SerializeField] private UnityEvent onInteracted = new UnityEvent();

    public string Id => id;
    public string DisplayName => displayName;
    public string HiddenWhenFlagTrueId => hiddenWhenFlagTrueId;
    public string RequiredFlagId => requiredFlagId;
    public bool RequiredFlagValue => requiredFlagValue;
    public UnityEvent OnInteracted => onInteracted;

    public bool IsAvailableForPeriod(TimePeriod period)
    {
        return period == TimePeriod.Day ? availableDuringDay : availableAtNight;
    }

    public void ConfigureRuntime(
        string objectId,
        string name,
        bool daytime,
        bool nighttime,
        string hideFlag = null,
        string requiredFlag = null,
        bool requiredValue = true)
    {
        id = objectId;
        displayName = name;
        availableDuringDay = daytime;
        availableAtNight = nighttime;
        hiddenWhenFlagTrueId = hideFlag;
        requiredFlagId = requiredFlag;
        requiredFlagValue = requiredValue;
    }

    public bool TryInteract()
    {
        if (!isActiveAndEnabled) return false;
        onInteracted?.Invoke();
        return true;
    }
}
