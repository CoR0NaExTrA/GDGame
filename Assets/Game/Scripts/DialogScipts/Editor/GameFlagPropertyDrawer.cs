using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(GameFlag))]
public class GameFlagPropertyDrawer : PropertyDrawer
{
    public override void OnGUI(
        Rect position,
        SerializedProperty property,
        GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var idProperty = GameFlagDrawerUtility.GetIdProperty(property);

        if (GameFlagDrawerUtility.IsFlagDefinition(property))
        {
            DrawDefinition(position, idProperty, label);
        }
        else
        {
            DrawReference(position, property, idProperty, label);
        }
        
        EditorGUI.EndProperty();
    }


    private void DrawDefinition(Rect position, SerializedProperty idProperty, GUIContent label)
    {
        position = EditorGUI.PrefixLabel(position, label);
        EditorGUI.PropertyField(position, idProperty, GUIContent.none);
    }


    private void DrawReference(Rect position, SerializedProperty property, SerializedProperty idProperty, GUIContent label)
    {
        string id = idProperty.stringValue;

        string buttonText;

        if (string.IsNullOrEmpty(id))
        {
            buttonText = "Select Flag...";
        }
        else if (GameFlagDrawerUtility.FlagExists(id))
        {
            buttonText = id;
        }
        else
        {
            buttonText = $"Missing Flag: {id}";
        }

        position = EditorGUI.PrefixLabel(position, label);

        if (GUI.Button(position, buttonText, EditorStyles.popup))
        {
            var popup = new GameFlagPopup(
                property.serializedObject.targetObject,
                property.propertyPath,
                id);

            PopupWindow.Show(position, popup);
        }
    }
}