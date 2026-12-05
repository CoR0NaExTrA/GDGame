using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;


[CustomPropertyDrawer(typeof(TypeSelectorAttribute))]
public class TypeSelectorDrawer : PropertyDrawer
{
    private static float ButtonSize => EditorGUIUtility.singleLineHeight;

    private static List<Type> _allTypes;

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        var propertyHeight = EditorGUI.GetPropertyHeight(property, label, true);

        var propertyRect = new Rect(position.x, position.y, position.width, propertyHeight);
        var buttonRect = new Rect(position.xMax - ButtonSize, position.y, ButtonSize, ButtonSize);

        if (GUI.Button(
            buttonRect,
            EditorGUIUtility.IconContent("_Menu"),
            EditorStyles.iconButton))
        {
            ShowTypeMenu(property);
        }

        var typeName = property.managedReferenceValue?.GetType().Name ?? "None";
        var newLabel = new GUIContent($"{property.displayName} ({typeName})");

        EditorGUI.PropertyField(propertyRect, property, newLabel, true);
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUI.GetPropertyHeight(property, label, true);
    }

    private void ShowTypeMenu(SerializedProperty property)
    {
        var menu = new GenericMenu();

        Type baseType = GetReferencedType();
        foreach (var type in GetAssignableTypes(baseType))
        {
            bool isSelected = property.managedReferenceValue?.GetType() == type;

            menu.AddItem(new GUIContent(type.Name), isSelected, () => SelectType(property, type));
        }
        menu.ShowAsContext();
    }

    private Type GetReferencedType()
    {
        Type fieldType = fieldInfo.FieldType;

        if (fieldType.IsArray)
        {
            return fieldType.GetElementType();
        }
        if (fieldType.IsGenericType &&
            fieldType.GetGenericTypeDefinition() == typeof(List<>))
        {
            return fieldType.GetGenericArguments()[0];
        }

        return fieldType;
    }

    private IEnumerable<Type> GetAssignableTypes(Type baseType)
    {
        EnsureCache();
        
        return _allTypes.Where(type => baseType.IsAssignableFrom(type));
    }

    private static void EnsureCache()
    {
        if (_allTypes != null)
        {
            return;
        }

        _allTypes = AppDomain.CurrentDomain.GetAssemblies()
            .Where(assembly => assembly.GetName().Name == "Assembly-CSharp")
            .SelectMany(assembly => assembly.GetTypes())
            .Where(type => !type.IsAbstract &&
                !type.IsInterface &&
                !type.ContainsGenericParameters)
            .ToList();
    }

    private void SelectType(SerializedProperty property, Type selectedType)
    {
        object newInstance = Activator.CreateInstance(selectedType);

        property.serializedObject.Update();
        property.managedReferenceValue = newInstance;
        property.serializedObject.ApplyModifiedProperties();
    }
}
