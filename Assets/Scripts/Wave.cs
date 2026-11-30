using UnityEngine;

//[CreateAssetMenu(fileName = "New Wave", menuName = "Tower Defense")]

[System.Serializable]
public class Wave
{
    public GameObject enemyPrefab;
    public int enemyCount = 5;
    public float spawnInterval = 1f;
    public float timeUntilNextWave = 5f;
}
