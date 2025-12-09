using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Enumeration;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.WSA;
using Application = UnityEngine.Application;

public class LevelEditorWindow : EditorWindow
{
    // List to hold level file paths
    private readonly List<string> _levelFiles = new List<string>();
    
    // Level name input field
    private string _levelName = "";
    
    private static void Initialize()
    {
        // Create and show the Level Editor window
        EditorWindow.GetWindow(typeof(LevelEditorWindow), true, "Level Editor");
    }

    private void Update()
    {
        // Refresh the list of level files every frame
        RefreshFiles();
    }

    [MenuItem("Window/Level Editor")]
    public static void ShowWindow()
    {
        Initialize();
    }

    // GUI method to create the window layout
    private void OnGUI()
    {
        // Level name input text field
        _levelName = EditorGUILayout.TextField( "Level Name:", _levelName );
        
        // Create file path
        var path = Path.Combine( Application.persistentDataPath, _levelName.ToLower() + ".json" );
        
        // Save level button
        if(GUILayout.Button("Save Level")) 
        {
            // For loop to check for duplicate level names
            // for (var i = 0; i < _levelFiles.Count; i++)
            // {
            //     var file = Path.GetFileNameWithoutExtension(_levelFiles[i]);
            //     if (file == levelName.ToLower())
            //     {
            //         Debug.LogWarning(levelName + " already exists. Choose a different name.");
            //         return;
            //     }
            // }

            // Foreach loop to check for duplicate level names
            // foreach (var filePath in _levelFiles)
            // {
            //     var file = Path.GetFileNameWithoutExtension(filePath);
            //     if (file != levelName.ToLower())
            //     {
            //         continue;
            //     }
            //     Debug.LogWarning(levelName + " already exists. Choose a different name.");
            //     return;
            // }

            // LINQ way to check for duplicate level names
            if (_levelFiles.Any(filePath => Path.GetFileNameWithoutExtension(filePath) == _levelName.ToLower()))
            {
                Debug.LogWarning(_levelName + " already exists. Choose a different name.");
                return;
            }

            // Collect level data to JSON and save to file
            var json = JsonUtility.ToJson( CollectLevelData(), true );
            File.WriteAllText( path, json ); 
            Debug.Log( "Saved level to: " + path + "\nlevel name: " + _levelName );
        }
        
        // Delete level button
        if (GUILayout.Button("DELETE")) 
        {
            // Delete the level file if it exists
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log("Deleted level: " + path + "\nlevel name:" + _levelName);
            }
            else
            {
                Debug.LogWarning("No Level found to delete at: " + path);
            }
        }
        
        GUILayout.Label("\nAvailable Levels:", EditorStyles.boldLabel);

        // for loop to create buttons for each level file
        // for (var i = 0; i < _levelFiles.Count; i++) 
        // {
        //     if (GUILayout.Button(Path.GetFileNameWithoutExtension(_levelFiles[i]))) // Load level button
        //     {
        //         Debug.Log(LevelLoader.LoadLevel(_levelFiles[i]) + "\n" + Path.GetFileNameWithoutExtension(_levelFiles[i]));
        //     }
        // }

        // foreach loop to create buttons for each level file
        // foreach (var file in _levelFiles) 
        // {
        //     if (GUILayout.Button(Path.GetFileNameWithoutExtension(file)))
        //     {
        //         Debug.Log(LevelLoader.LoadLevel(file) + "\n" + Path.GetFileNameWithoutExtension(file));
        //     }
        // }
        
        // LINQ to create buttons for each level file /* Dont understand this */
        _levelFiles 
            .Where(file => GUILayout.Button(Path.GetFileNameWithoutExtension(file)))
            .ToList()
            .ForEach(file => levelBuilder(LevelLoader.LoadLevel(file) ));

        if (GUILayout.Button("Place Block"))
        {
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.AddComponent<PlacedObject>();
            cube.name = "Cube";
            cube.transform.position = new Vector3(1, 0, 0);
            cube.transform.rotation = Quaternion.identity;
        }
    }

    private void levelBuilder(LevelData data)
    {
        foreach (var p in data.gameObjects)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube); // working with cubes for now
            obj.AddComponent<PlacedObject>();
            obj.transform.position = p.transform.position;
            obj.transform.rotation = p.transform.rotation;
            obj.name = p.name;
        }
    }
    
    // Method to refresh the list of level files if directory does not exist create it
    private void RefreshFiles()
    {
        _levelFiles.Clear();
        var folder = Application.persistentDataPath;
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        string[] files = Directory.GetFiles(folder, "*.json");
        _levelFiles.AddRange(files);
    }
    

    private object CollectLevelData()
    {
        var data = new LevelData();
        // Collect data from all PlacedObject instances in the scene
        data.positions.Clear();
        data.prefabNames.Clear();
        data.rotations.Clear();
        data.gameObjects.Clear();
        
        foreach (var obj in FindObjectsByType<PlacedObject>(FindObjectsSortMode.None))
        {
            data.gameObjects.Add(obj.gameObject);
            data.positions.Add(obj.transform.position);
            data.prefabNames.Add(obj.name);
            data.rotations.Add(obj.transform.rotation.eulerAngles);
        }
        return data;
    }
    
    // Class to represent level data
    public class LevelData
    {
        public List<PlacedObject> Objects = new List<PlacedObject>();

        // Lists to hold level data
        public List<Vector3> positions = new();
        public List<string> prefabNames = new();
        public List<Vector3> rotations = new();
        
        public List<GameObject> gameObjects = new();
    }
    
    // Class to represent a placed object in the level
    public class PlacedObject : MonoBehaviour
    {
        public string prefabName;
        public Vector3 prefabPosition;
        public Vector3 prefabRotation;
    }
}