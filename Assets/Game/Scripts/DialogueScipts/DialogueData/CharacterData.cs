using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "CharacterData", menuName = "Dialogue/CharacterData")]
public class CharacterData : ScriptableObject
{
    [field: SerializeField]
    public string Name { get; private set; }

    [field: SerializeField]
    public AudioClip TalkSfx { get; private set; }

    [SerializeField] private List<CharacterExpression> _expressions;

    public IReadOnlyList<CharacterExpression> Expressions {  get => _expressions; }

    public Sprite GetPortrait(string expressionId)
    {
        foreach (var expression in _expressions)
        {
            if (expression.Id == expressionId)
                return expression.Portrait;
        }

        return null;
    }

    public bool HasExpression(string expressionId)
    {
        return Expressions.Any(expression => expression.Id == expressionId);
    }

    private void OnValidate()
    {
        var ids = new HashSet<string>();

        foreach (var expression in _expressions)
        {
            if (string.IsNullOrWhiteSpace(expression.Id))
            {
                Debug.LogWarning(
                    $"Character '{name}' has an expression with an empty ID.",
                    this);
                continue;
            }

            if (!ids.Add(expression.Id))
            {
                Debug.LogWarning(
                    $"Character '{name}' has duplicate expression ID '{expression.Id}'.",
                    this);
            }
        }
    }
}
