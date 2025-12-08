using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class LevelData : MonoBehaviour
{
    public List<Vector3> positions = new();
    public List<string> prefabNames = new();
        
    public string path = "Assets/leveldata.json";
        
        

    public void CollectLevelData()
    {
        LevelData data = new();
        foreach (var obj in FindObjectsByType<PlacedObject>(FindObjectsSortMode.None))
        {
            if (obj == null) continue;
            data.positions.Add(obj.transform.position);
            data.prefabNames.Add(obj.name);
        }
    }
}
