using DamageNumbersPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Audio;

public class EnemyController : MonoBehaviour
{
    public SimpleMap mapController;
    public GameManager gameManager;
    public List<EnemyOrder> enemyList;
    public GameObject TowerEmpty;
    public List<GameObject> activeEnemies;
    public List<Wave> Waves;
    public event System.Action OnEmptyList;
    private Wave activeWave;
    private int spawningDone = 0;
    public AudioSource source;
    public List<AudioClip> clipList;
    public event System.Action<GameObject> OnEnemyRemoved;
    public event System.Action<List<EnemyOrder>> OnStartSpawning;
    public DamageNumber spawnNumber;

    public void Start()
    {
        
    }

    public void StartSpawning(int Wave)
    {
        spawningDone = 0;
        
        activeWave = Waves[Wave];
        enemyList = activeWave.EnemyOrders;

        OnStartSpawning?.Invoke(enemyList);

        for (int i = 0; i < enemyList.Count; i++)
        {           
            WaveDifficultyPopup(mapController.paths[i].Nodes[0].transform.position + (Vector3.up * 2f), enemyList[i]?.Enemies?.Count ?? 0 );
            if (enemyList[i]?.Enemies != null)
            {
                StartCoroutine(SpawnEnemies(i));
            }
            
        }
    }
    public IEnumerator SpawnEnemies(int index)
    {
        foreach (var item in enemyList[index].Enemies)
        {
            yield return new WaitForSeconds(UnityEngine.Random.Range(activeWave.waitTimeBasic - activeWave.waitTimeRandomBound, activeWave.waitTimeBasic + activeWave.waitTimeRandomBound));

            var spawn = Instantiate(item, mapController.paths[index].Nodes[0].transform.position + (Vector3.up * 0.5f), Quaternion.identity, this.transform);   

            spawn.GetComponent<GenericEnemy>().Init(mapController.paths[index].Nodes, this);

            activeEnemies.Add(spawn);
            
        }

        spawningDone++;

        yield return null;
    }

    public void RemoveEnemy(GameObject enemy,DeathType dType, Enemy enemyStats)  //Yes i left the name because its funny ;)
    {
        if (dType == DeathType.EndOfMap)
        {
            source.PlayOneShot(clipList[UnityEngine.Random.Range(0, clipList.Count)]);
            gameManager.DamagePlayer(enemyStats);
        }

        OnEnemyRemoved?.Invoke(enemy);

        activeEnemies.Remove(enemy);

        if (activeEnemies.Count == 0 && spawningDone == enemyList.Count)
        {
            OnEmptyList?.Invoke();
            activeEnemies.Clear();
        }        
    }

    private void WaveDifficultyPopup(Vector3 spawnPosition, int count )
    {
        spawnNumber.Spawn(spawnPosition, $"{count} enemies");
    }

}

public enum DeathType
{
    Tower,
    EndOfMap
}
