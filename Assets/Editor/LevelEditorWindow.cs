using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class LevelEditorWindow : EditorWindow
{
    
    private string _levelName = "NewLevel";
    private static void Initialize()
    {
        var window = (LevelEditorWindow)EditorWindow.GetWindow(typeof(LevelEditorWindow), true, "Level Editor");

    }

    [MenuItem("Window/Level Editor")]
    public static void ShowWindow()
    {
        Initialize();
    }

    private void OnGUI()
    {
        GUILayout.Label("" + "Level Editor", EditorStyles.boldLabel);
        
        _levelName = EditorGUILayout.TextField("Level Name:", _levelName);
        
        if (GUILayout.Button("Save Level"))
        {
            Debug.Log($"Level '{_levelName}' saved!");
        }
    }
    
}


