using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogNode", menuName = "Dialogue/DialogueSequenceNode")]
public class DialogueSequenceNode : DialogueNode
{
    [SerializeField]
    private List<DialogueLine> _lines;
    public IReadOnlyList<DialogueLine> Lines { get => _lines; }

    [SerializeReference]
    private List<DialogueAction> _onStartActions;
    public IReadOnlyList<DialogueAction> OnStartActions { get => _onStartActions; }

    [SerializeReference]
    private List<DialogueAction> _onExitActions = new() { new SetGameFlagAction() };
    public IReadOnlyList<DialogueAction> OnExitActions { get => _onExitActions; }

    [field: SerializeField]
    public DialogueNode NextNode { get; private set; }

    private void OnValidate()
    {
        foreach (var line in Lines)
        {
            if (!line.Speaker.HasExpression(line.ExpressionId))
            {

                Debug.LogWarning($"Invalid expression ID \"{line.ExpressionId}\" in {this}.", this);
            }
        }
    }
}
