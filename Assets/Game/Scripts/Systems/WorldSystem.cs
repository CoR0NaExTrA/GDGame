using UnityEngine;

public class WorldSystem : MonoBehaviour
{
    private void Start()
    {
        SubscribeToSession();
        RefreshWorld();
    }

    private void OnDestroy()
    {
        UnsubscribeFromSession();
    }

    public bool IsAvailable(InteractableObject target)
    {
        if (target == null || GameSession.Instance == null) return false;

        GameSession session = GameSession.Instance;
        if (!target.IsAvailableForPeriod(session.Period)) return false;
        if (!string.IsNullOrEmpty(target.HiddenWhenFlagTrueId) && session.GetFlag(target.HiddenWhenFlagTrueId)) return false;
        if (!string.IsNullOrEmpty(target.RequiredFlagId) && session.GetFlag(target.RequiredFlagId) != target.RequiredFlagValue) return false;

        return true;
    }

    public void RefreshWorld()
    {
        if (GameSession.Instance == null) return;

        InteractableObject[] objects = FindObjectsByType<InteractableObject>(FindObjectsInactive.Include);
        foreach (InteractableObject sceneObject in objects)
        {
            sceneObject.gameObject.SetActive(IsAvailable(sceneObject));
        }
    }

    /// <summary>Метод для вызова из UnityEvent: устанавливает флаг в true.</summary>
    public void SetFlagTrue(string flagId)
    {
        if (GameSession.Instance != null && !string.IsNullOrEmpty(flagId))
            GameSession.Instance.SetFlag(flagId, true);
    }

    /// <summary>Метод для вызова из UnityEvent: устанавливает флаг в false.</summary>
    public void SetFlagFalse(string flagId)
    {
        if (GameSession.Instance != null && !string.IsNullOrEmpty(flagId))
            GameSession.Instance.SetFlag(flagId, false);
    }

    private void HandleFlagChanged(string flagId, bool value)
    {
        RefreshWorld();
    }

    private void SubscribeToSession()
    {
        if (GameSession.Instance == null) return;
        UnsubscribeFromSession();

        GameSession.Instance.OnStatsChanged += RefreshWorld;
        GameSession.Instance.OnFlagChanged += HandleFlagChanged;
        GameSession.Instance.OnSessionReloaded += RefreshWorld;
    }

    private void UnsubscribeFromSession()
    {
        if (GameSession.Instance == null) return;

        GameSession.Instance.OnStatsChanged -= RefreshWorld;
        GameSession.Instance.OnFlagChanged -= HandleFlagChanged;
        GameSession.Instance.OnSessionReloaded -= RefreshWorld;
    }
}
