using System;
using UnityEngine;

[Serializable]
public class NegatedCondition : Condition
{
    [TypeSelector, SerializeReference] private Condition _baseCondition;

    public override bool Evaluate()
    {
        return !_baseCondition.Evaluate();
    }
}
