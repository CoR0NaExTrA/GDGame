using System;
using UnityEngine;

[Serializable]
public class SetGameFlagAction : DialogueAction
{
    [SerializeField] private GameFlag _flag;
    [SerializeField] private bool _value = true;

    public override void Execute()
    {
        _flag.SetValue(_value);
    }
}
