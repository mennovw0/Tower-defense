using System.Collections;
using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public Wave[] waves;
    private int currentWave;
    [SerializeField] private Transform spawnPoint;

    private void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        // Loop door alle waves in de lijst
        foreach (Wave wave in waves)
        {
            // Verhoog het huidige wavenummer met 1
            currentWave++;
            // Print in de console welke wave gestart wordt
            Debug.Log("wave " + currentWave);
            // Herhaal de loop voor het ingestelde aantal enemies
            for (int i = 0; i < wave.enemyCount; i++)
            {
                // Spawn de enemy op de locatie van het spawnpoint
                // Quaternion.identity zorgt voor een neutrale rotatie
                Instantiate(wave.enemyPrefab, spawnPoint.position, Quaternion.identity);

                // Pauzeer de Coroutine voordat de volgende enemy wordt gespawnd
                yield return new WaitForSeconds(wave.spawnInterval);
            }
            // Alle enemies van deze wave zijn gespawnd
            // Wacht voordat de volgende wave gestart wordt
            yield return new WaitForSeconds(wave.timeUntilNextWave);
        }
        Debug.Log("All waves spawned!");
    }
}