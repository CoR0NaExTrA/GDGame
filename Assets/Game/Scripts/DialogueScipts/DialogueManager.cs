using DialogueSystems;
using System.Collections.Generic;
using UnityEngine;

public class DialogueManager : MonoBehaviour
{

    [SerializeField] private DialogueUI _dialogueUI;

    private InteractionSystem interactionSystem;

    private DialogueNode _currentNode;

    private int _currentLineIndex;

    private DialogueState _currentState = DialogueState.Inactive;

    public enum DialogueState
    {
        Inactive,
        DisplayingLine,
        WaitingForChoice
    }

    public static DialogueManager Instance;


    public void Awake()
    {
        interactionSystem = FindFirstObjectByType<InteractionSystem>();

        Instance = this;
    }

    public void StartDialogue(DialogueNode entryNode)
    {
        if (_currentState != DialogueState.Inactive)
        {
            return;
        }

        EnterNode(entryNode);
        _dialogueUI.Show();

        if (interactionSystem != null)
            interactionSystem.SetModalLock(true);
    }

    private void EndDialogue()
    {
        _currentNode = null;
        _dialogueUI.Hide();
        _currentState = DialogueState.Inactive;

        if (interactionSystem != null)
            interactionSystem.SetModalLock(false);
    }

    private void EnterNode(DialogueNode node)
    {
        //on start actions
        _currentNode = node;
        switch (_currentNode)
        {
            case DialogueSequenceNode sequenceNode:
                EnterSequence(sequenceNode);
                break;
            case DialogueChoiceNode choiceNode:
                EnterChoice(choiceNode);
                break;
        }
    }

    private void EnterSequence(DialogueSequenceNode node)
    {
        _currentState = DialogueState.DisplayingLine;

        ExecuteActions(node.OnStartActions);
        _currentLineIndex = 0;
        ProccessLine();
    }

    private void EnterChoice(DialogueChoiceNode node)
    {
        _currentState = DialogueState.WaitingForChoice;

        _dialogueUI.DisplayChoices(node.Choices);
        _dialogueUI.ChoiceSelected += SelectChoice;
    }

    private void AdvanceDialogue(DialogueNode nextNode)
    {
        //on end actions

        if (nextNode == null)
        {
            EndDialogue();
            return;
        }

        EnterNode(nextNode);
    }

    private void ExecuteActions(IReadOnlyList<DialogueAction> actions)
    {
        foreach (var action in actions)
        {
            action.Execute();
        }
    }

    public void ProccessLine()
    {
        if (_currentState != DialogueState.DisplayingLine)
        {
            return;
        }

        var node = (DialogueSequenceNode)_currentNode;

        if (_currentLineIndex >= node.Lines.Count)
        {
            ExecuteActions(node.OnExitActions);
            AdvanceDialogue(node.NextNode);
            return;
        }

        var line = node.Lines[_currentLineIndex];
        _dialogueUI.DisplayLine(line);

        _currentLineIndex++;
    }

    public void SelectChoice(int choiceIndex)
    {
        if (_currentNode is not DialogueChoiceNode choiceNode)
            return;

        if (choiceIndex < 0 || choiceIndex >= choiceNode.Choices.Count)
            return;

        var selectedChoice = choiceNode.Choices[choiceIndex];

        _dialogueUI.ChoiceSelected -= SelectChoice;
        AdvanceDialogue(selectedChoice.NextNode);
    }

}
