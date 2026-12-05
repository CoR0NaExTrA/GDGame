using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class AnyCondition : Condition
{
    [TypeSelector, SerializeReference] private List<Condition> _conditions;

    public override bool Evaluate()
    {
        return _conditions.Any(condition => condition.Evaluate());
    }
}