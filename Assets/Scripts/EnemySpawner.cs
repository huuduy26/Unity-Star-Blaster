using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] WaveConfigSo[] waveConfigs;
    [SerializeField] float timeBetweenWaves = 5f;
    [SerializeField] bool isLooping ;

    WaveConfigSo currentWave;


    void Start()
    {
        StartCoroutine(SpawnEnemies()); 
    }

    IEnumerator SpawnEnemies()
    {
        do
        {
            foreach (WaveConfigSo wave in waveConfigs)
            {
                currentWave = wave;
                for (int i = 0; i < currentWave.GetEnemyCount(); i++)
                {
                Instantiate(currentWave.GetEnemyPrefab(0), currentWave.GetStartingWayPoint().position, Quaternion.identity, transform);
                yield return new WaitForSeconds(currentWave.GetRandomEnemySpawnTime());
                }
                yield return new WaitForSeconds(timeBetweenWaves);            
            }
        } while (isLooping);
    }

    public WaveConfigSo GetCurrentWave()
    {
        return currentWave;
    }
}
