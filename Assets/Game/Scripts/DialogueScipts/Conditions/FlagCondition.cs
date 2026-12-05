using System;
using UnityEngine;

[Serializable]
public class FlagCondition : Condition
{
    [SerializeField] private GameFlag _flag;

    public override bool Evaluate()
    {
        return _flag.GetValue();
    }
}
