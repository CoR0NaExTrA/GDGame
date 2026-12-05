using System;
using UnityEngine;

[Serializable]
public struct DialogueEntry
{
    [TypeSelector, SerializeReference]
    private Condition _condition;

    [field: SerializeField] public int Priority { get; private set; }
    [SerializeField] private DialogueNode _entryNode;

    public bool IsAvailable
    {
        get
        {
            return _condition?.Evaluate() ?? true;
        }
    }

    public void EnterDialogue()
    {
        DialogueManager.Instance.StartDialogue(_entryNode);
    }

}
