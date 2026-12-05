using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class GameFlagDrawerUtility
{
    private static List<GameFlagDatabase> _databases;
    private static HashSet<string> _flagIds;
    private static bool _cacheInitialized;

    static GameFlagDrawerUtility()
    {
        EditorApplication.projectChanged += InvalidateCache;
    }

    public static List<GameFlagDatabase> GetDatabases()
    {
        EnsureCache();
        return _databases;
    }

    public static SerializedProperty GetFlagsProperty(SerializedObject serializedObject)
    {
        FieldInfo[] fields = typeof(GameFlagDatabase).GetFields(
            BindingFlags.Instance |
            BindingFlags.Public |
            BindingFlags.NonPublic);

        foreach (FieldInfo field in fields)
        {
            if (field.FieldType != typeof(List<GameFlag>))
                continue;

            return serializedObject.FindProperty(field.Name);
        }

        return null;
    }

    public static SerializedProperty GetIdProperty(SerializedProperty flagProperty)
    {
        // Auto-property serialized backing field
        var idProperty = flagProperty.FindPropertyRelative(
            "<Id>k__BackingField");

        // Fallback if Id is later changed to a regular serialized field
        if (idProperty == null)
        { 
            idProperty = flagProperty.FindPropertyRelative("Id");
        }

        return idProperty;
    }

    public static bool IsFlagDefinition(SerializedProperty property)
    {
        var serializedObject = property.serializedObject;

        if (!(serializedObject.targetObject
              is GameFlagDatabase))
        {
            return false;
        }    

        var flagsProperty = GetFlagsProperty(serializedObject);

        if (flagsProperty == null)
            return false;

        return property.propertyPath.StartsWith(
            flagsProperty.propertyPath + ".Array.data[");
    }

    public static bool FlagExists(string id)
    {
        if (string.IsNullOrEmpty(id))
            return false;

        EnsureCache();

        return _flagIds.Contains(id);
    }

    public static void InvalidateCache()
    {
        _cacheInitialized = false;
        _databases = null;
        _flagIds = null;
    }

    private static void EnsureCache()
    {
        if (_cacheInitialized)
            return;

        _databases = new List<GameFlagDatabase>();
        _flagIds = new HashSet<string>();

        string[] guids = AssetDatabase.FindAssets(
            "t:GameFlagDatabase");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            var database =
                AssetDatabase.LoadAssetAtPath<GameFlagDatabase>(path);

            if (database == null)
                continue;

            _databases.Add(database);

            var serializedObject = new SerializedObject(database);

            var flagsProperty =
                GetFlagsProperty(serializedObject);

            if (flagsProperty == null)
                continue;

            for (int i = 0; i < flagsProperty.arraySize; i++)
            {
                var flagProperty =
                    flagsProperty.GetArrayElementAtIndex(i);

                var idProperty = GetIdProperty(flagProperty);

                if (idProperty == null)
                    continue;

                string id = idProperty.stringValue;

                if (!string.IsNullOrEmpty(id))
                    _flagIds.Add(id);
            }
        }

        _cacheInitialized = true;
    }
}