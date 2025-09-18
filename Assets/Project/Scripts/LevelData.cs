// LevelData.cs
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    [System.Serializable]
    public class Wave
    {
        public GameObject enemyPrefab; // Prefab of enemy to spawn
        public int count = 1;          // Number of enemies from that prefab
    }

    // Waves that make up this level
    public Wave[] waves;
}
