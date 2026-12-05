using System;
using UnityEngine;

[Serializable]
public struct GameFlag
{
    [field: SerializeField]
    public string Id { get; private set; }

    public bool GetValue()
    {
        return GameSession.EnsureExists().GetFlag(Id);
    }

    public void SetValue(bool value)
    {
        GameSession.EnsureExists().SetFlag(Id, value);
    }
}