using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Assemblies;
using static UnityEngine.EventSystems.EventTrigger;

public class DilaogueSelector : MonoBehaviour
{
    [SerializeField] private List<DialogueEntry> _entries;

    public void StartDialogue()
    {
        DialogueEntry? currentEntry = null;

        foreach (var entry in _entries)
        {
            if (!entry.IsAvailable)
            {
                continue;
            }
            if (currentEntry == null || currentEntry.Value.Priority < entry.Priority)
            {
                currentEntry = entry;
            }
        }

        if (currentEntry == null)
        {
            return;
        }

        currentEntry.Value.EnterDialogue();
    }
}
