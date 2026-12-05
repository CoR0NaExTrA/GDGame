using System;
using UnityEngine;

[Serializable]
public struct CharacterExpression
{
    [field: SerializeField]
    public Sprite Portrait { get; private set; }

    [field: SerializeField]
    public string Id { get; private set; }
}
