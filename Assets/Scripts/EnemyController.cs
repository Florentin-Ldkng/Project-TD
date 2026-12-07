using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public SimpleMap mapController;
    public List<EnemyOrder> enemyList;

    public GameObject TowerEmpty;
    public List<GameObject> activeEnemies;
    public List<Wave> Waves;
    
    public event System.Action OnEmptyList;

    private Wave activeWave;
    private bool spawningDone = false;
    
    public void Start()
    {
        
    }

    public void StartSpawning(int Wave)
    {
        spawningDone = false;
        
        activeWave = Waves[Wave];
        enemyList = activeWave.EnemyOrders;

        for (int i = 0; i < enemyList.Count; i++)
        {
            StartCoroutine(SpawnEnemies(i));
        }
    }
    public IEnumerator SpawnEnemies(int index)
    {
        foreach (var item in enemyList[index].Enemies)
        {
            yield return new WaitForSeconds(Random.Range(activeWave.waitTimeBasic - activeWave.waitTimeRandomBound, activeWave.waitTimeBasic + activeWave.waitTimeRandomBound));

            var spawn = Instantiate(item, mapController.paths[index].Nodes[0].transform.position + (Vector3.up * 0.5f), Quaternion.identity, this.transform);

            spawn.GetComponent<GenericEnemy>().Path = mapController.paths[index].Nodes;

            activeEnemies.Add(spawn);
            
        }

        spawningDone = true;

        yield return null;
    }

    public void RemoveEnemy(GameObject enemy)
    {
        TowerEmpty.BroadcastMessage("RemoveEnemy", enemy);

        activeEnemies.Remove(enemy);

        if (activeEnemies.Count == 0 && spawningDone)
        {
            OnEmptyList?.Invoke();
            activeEnemies.Clear();
        }
    }

}
