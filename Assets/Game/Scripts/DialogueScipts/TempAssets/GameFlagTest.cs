using System.Collections.Generic;
using UnityEngine;

public class GameFlagTest : MonoBehaviour 
{
    [SerializeField] private List<GameFlag> _flags;
    [TypeSelector, SerializeReference] private Condition condition;
    public void ShowValue()
    {
        foreach (GameFlag flag in _flags)
        {
            Debug.Log($"{flag.Id}: {flag.GetValue()}");
        }
    }
}
