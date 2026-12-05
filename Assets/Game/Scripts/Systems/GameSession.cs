using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GameSession : MonoBehaviour
{
    public const int MaxEnergy = 100;
    public const string DefaultLocation = "TestScene";

    public static GameSession Instance { get; private set; }

    private GameData data = new GameData();
    private readonly Dictionary<string, bool> flagCache = new Dictionary<string, bool>(StringComparer.Ordinal);

    public event Action OnStatsChanged;
    public event Action<string, bool> OnFlagChanged;
    public event Action OnLocationChanged;
    public event Action OnSessionReloaded;

    public int Day => data.dayNumber;
    public TimePeriod Period => data.period;
    public int Energy => data.energy;
    public string CurrentLocation => data.currentLocation;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        EnsureExists();
    }


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        ApplyData(GameData.CreateNew(DefaultLocation));
    }

    private static GameSession EnsureExists()
    {
        if (Instance != null) return Instance;
        GameObject sessionObject = new GameObject("GameSession");
        return sessionObject.AddComponent<GameSession>();
    }

    public void SetTime(int energy, int dayNumber, TimePeriod period)
    {
        int clampedEnergy = Mathf.Clamp(energy, 0, MaxEnergy);
        int clampedDay = Mathf.Max(1, dayNumber);

        if (data.energy == clampedEnergy && data.dayNumber == clampedDay && data.period == period)
            return;

        data.energy = clampedEnergy;
        data.dayNumber = clampedDay;
        data.period = period;
        OnStatsChanged?.Invoke();
    }

    public void SetCurrentLocation(string value)
    {
        string normalized = string.IsNullOrWhiteSpace(value) ? DefaultLocation : value;
        if (data.currentLocation == normalized) return;
        data.currentLocation = normalized;
        OnLocationChanged?.Invoke();
    }

    public bool GetFlag(string id)
    {
        if (string.IsNullOrWhiteSpace(id)) return false;
        return flagCache.TryGetValue(id, out bool value) && value;
    }

    public void SetFlag(string id, bool value)
    {
        if (string.IsNullOrWhiteSpace(id)) return;
        if (flagCache.TryGetValue(id, out bool existing) && existing == value) return;

        flagCache[id] = value;
        OnFlagChanged?.Invoke(id, value);
    }

    public bool AreAllFlagsTrue(params string[] ids)
    {
        if (ids == null) return true;
        foreach (string id in ids)
            if (!GetFlag(id)) return false;
        return true;
    }

    public bool IsAnyFlagTrue(params string[] ids)
    {
        if (ids == null) return false;
        foreach (string id in ids)
            if (GetFlag(id)) return true;
        return false;
    }

    public void StartNewGame(string initialLocation = DefaultLocation)
    {
        ApplyData(GameData.CreateNew(initialLocation));
    }

    public bool SaveGame()
    {
        SyncFlagsToData();
        return SaveSystem.Save(data);
    }

    public SaveLoadStatus LoadGame()
    {
        SaveLoadStatus status = SaveSystem.Load(out GameData loaded);
        if (status == SaveLoadStatus.Loaded)
        {
            ApplyData(loaded);
        }
        return status;
    }

    private void ApplyData(GameData source)
    {
        data = source == null ? GameData.CreateNew(DefaultLocation) : source.Clone();
        data.Normalize();

        flagCache.Clear();
        foreach (FlagEntry entry in data.flags)
        {
            if (entry != null && !string.IsNullOrWhiteSpace(entry.id))
                flagCache[entry.id] = entry.value;
        }

        OnSessionReloaded?.Invoke();
        OnStatsChanged?.Invoke();
        OnLocationChanged?.Invoke();
    }

    private void SyncFlagsToData()
    {
        data.flags.Clear();
        foreach (var pair in flagCache)
        {
            data.flags.Add(new FlagEntry(pair.Key, pair.Value));
        }
    }
}
