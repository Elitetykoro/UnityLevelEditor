using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LevelLoader : MonoBehaviour
{
    public GameObject[] prefabsLibrary;
    private Dictionary<string, GameObject> _prefabDictionary;

    private void Start()
    {
        _prefabDictionary = new Dictionary<string, GameObject>();
        foreach (var p in prefabsLibrary)
        {
            _prefabDictionary[p.name] = p;
        }
    }

    public static LevelEditorWindow.LevelData LoadLevel(string levelName)
    {
        var path = Path.Combine(Application.persistentDataPath, levelName);
        if (!File.Exists(path))
        {
            Debug.LogWarning("No Level found");
            return null;
        }
        
        var json = File.ReadAllText(path);
        return JsonUtility.FromJson<LevelEditorWindow.LevelData>(json);
    }
    
}
