using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class AllCondition : Condition
{
    [TypeSelector, SerializeReference] private List<Condition> _conditions;

    public override bool Evaluate()
    {
        return _conditions.All(condition => condition.Evaluate());
    }
}
