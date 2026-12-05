using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameFlagDatabase", menuName = "Scriptable Objects/GameFlagDatabase")]
public class GameFlagDatabase : ScriptableObject
{
    [SerializeField] private List<GameFlag> _flags;
    public IReadOnlyCollection<GameFlag> Flags { get { return _flags; } }
}