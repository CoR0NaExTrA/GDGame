using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class GameFlagPopup : PopupWindowContent
{
    private readonly Object _target;
    private readonly string _propertyPath;
    private readonly string _currentId;

    private List<GameFlagDatabase> _databases;
    private List<bool> _expanded;

    private Vector2 _scrollPosition;

    private int _creatingDatabase = -1;
    private string _newFlagId = "";

    public GameFlagPopup(
        Object target,
        string propertyPath,
        string currentId)
    {
        _target = target;
        _propertyPath = propertyPath;
        _currentId = currentId;

        RefreshDatabases();
    }

    public override Vector2 GetWindowSize()
    {
        return new Vector2(320, 400);
    }

    public override void OnGUI(Rect rect)
    {
        EditorGUILayout.LabelField(
            "Select Game Flag",
            EditorStyles.boldLabel);

        _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

        for (int i = 0; i < _databases.Count; i++)
        {
            DrawDatabase(i);
        }

        EditorGUILayout.EndScrollView();

        if (_databases.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "No GameFlagDatabase assets found.",
                MessageType.Warning);
        }
    }

    private void RefreshDatabases()
    {
        _databases = GameFlagDrawerUtility.GetDatabases();

        _expanded = new List<bool>();

        foreach (var database in _databases)
            _expanded.Add(false);
    }

    private void DrawDatabase(int index)
    {
        var database = _databases[index];

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        
        _expanded[index] = EditorGUILayout.Foldout(
            _expanded[index],
            database.name,
            true);

        if (_expanded[index])
        {
            EditorGUI.indentLevel++;

            var serializedObject = new SerializedObject(database);

            var flagsProperty =
                GameFlagDrawerUtility.GetFlagsProperty(
                    serializedObject);

            if (flagsProperty != null)
            {
                for (int i = 0; i < flagsProperty.arraySize; i++)
                {
                    var flagProperty =
                        flagsProperty.GetArrayElementAtIndex(i);

                    var idProperty =
                        GameFlagDrawerUtility.GetIdProperty(
                            flagProperty);

                    if (idProperty == null)
                        continue;

                    DrawFlag(idProperty.stringValue);
 
                }
            }

            DrawCreateButton(index);

            EditorGUI.indentLevel--;
        }
        EditorGUILayout.EndVertical();
    }

    private void DrawFlag(string id)
    {
        EditorGUILayout.BeginHorizontal();

        if (string.IsNullOrEmpty(id))
        {
            EditorGUILayout.LabelField(
                "<Empty Flag>",
                EditorStyles.miniLabel);

            return;
        }

        bool isSelected = id == _currentId;

        GUIStyle style = new GUIStyle(EditorStyles.label)
        {
            fontStyle = isSelected? FontStyle.Bold: FontStyle.Normal
        };

        Rect rowRect = GUILayoutUtility.GetRect(
            0, EditorGUIUtility.singleLineHeight,
            GUILayout.ExpandWidth(true));

        Rect buttonRect = rowRect;
        buttonRect.xMin += 15f;

        if (isSelected)
        {
            GUIContent checkmark = EditorGUIUtility.IconContent("Valid");

            GUI.Label(
                new Rect(rowRect.x, rowRect.y, 30f, rowRect.height), checkmark);
        }

        if (rowRect.Contains(Event.current.mousePosition))
        {
            EditorGUI.DrawRect(
                rowRect,
                EditorGUIUtility.isProSkin
                    ? new Color(1f, 1f, 1f, 0.12f)
                    : new Color(0f, 0f, 0f, 0.08f));

        }

        if (GUI.Button(buttonRect, id, style))
        {
            SelectFlag(id);
        }

        EditorGUILayout.EndHorizontal();
    }

    private void DrawCreateButton(int databaseIndex)
    {
        if (_creatingDatabase != databaseIndex)
        {
            if (GUILayout.Button("+ Create New Flag"))
            {
                _creatingDatabase = databaseIndex;
                _newFlagId = "";
            }

            return;
        }

        EditorGUILayout.BeginVertical(
            EditorStyles.helpBox);

        EditorGUILayout.LabelField(
            "New Flag",
            EditorStyles.boldLabel);

        _newFlagId = EditorGUILayout.TextField(
            "ID",
            _newFlagId);

        EditorGUILayout.BeginHorizontal();

        if (GUILayout.Button("Cancel"))
        {
            _creatingDatabase = -1;
            _newFlagId = "";
        }

        bool canCreate =
            !string.IsNullOrWhiteSpace(_newFlagId) &&
            !GameFlagDrawerUtility.FlagExists(_newFlagId);

        using (new EditorGUI.DisabledScope(!canCreate))
        {
            if (GUILayout.Button("Create"))
            {
                CreateFlag(databaseIndex, _newFlagId);
            }
        }

        EditorGUILayout.EndHorizontal();

        if (!string.IsNullOrWhiteSpace(_newFlagId) &&
            GameFlagDrawerUtility.FlagExists(_newFlagId))
        {
            EditorGUILayout.HelpBox(
                "A flag with this ID already exists.",
                MessageType.Warning);
        }

        EditorGUILayout.EndVertical();
    }

    private void CreateFlag(int databaseIndex, string id)
    {
        var database = _databases[databaseIndex];

        var serializedObject = new SerializedObject(database);
        serializedObject.Update();

        var flagsProperty =
            GameFlagDrawerUtility.GetFlagsProperty(
                serializedObject);

        if (flagsProperty == null)
            return;

        Undo.RecordObject(database, "Create Game Flag");

        int newIndex = flagsProperty.arraySize;

        flagsProperty.InsertArrayElementAtIndex(newIndex);

        var newFlagProperty =
            flagsProperty.GetArrayElementAtIndex(newIndex);

        var idProperty =
            GameFlagDrawerUtility.GetIdProperty(
                newFlagProperty);

        if (idProperty == null)
            return;

        idProperty.stringValue = id;

        serializedObject.ApplyModifiedProperties();

        EditorUtility.SetDirty(database);

        SelectFlag(id);
    }

    private void SelectFlag(string id)
    {
        var serializedObject = new SerializedObject(_target);

        serializedObject.Update();

        var flagProperty =
            serializedObject.FindProperty(_propertyPath);

        if (flagProperty == null)
            return;

        var idProperty =
            GameFlagDrawerUtility.GetIdProperty(
                flagProperty);

        if (idProperty == null)
            return;

        idProperty.stringValue = id;

        serializedObject.ApplyModifiedProperties();

        editorWindow.Close();
    }
}