using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct Wave
{
    public float spawnDelay;
    public GameObject zombiePrefab; 
    public int count;
}

[CreateAssetMenu(fileName = "NewLevelData", menuName = "PlantsVsZombies/Level Data")]
public class LevelData : ScriptableObject
{
    public List<Wave> waves;
}
