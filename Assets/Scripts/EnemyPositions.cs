using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPositions : MonoBehaviour
{
    private Dictionary<(int, int), Dictionary<int, Enemy>> enemyPositions = new Dictionary<(int, int), Dictionary<int, Enemy>>(); //inner dictionary is accessed by instance id
    [SerializeField] private Path[] paths;
    private EnemySpawner spawner;
    void Start()
    {
        //StartCoroutine(PrintFps());
        InitializeGrid();
        spawner = GetComponent<EnemySpawner>();
    }

    private void InitializeGrid()
    {
        foreach (Path path in paths)
        {
            path.InitializePoints();
            List<(int, int)> coords = path.GetCoordinateList();
            for (int i = 0; i < coords.Count; i++) 
            {
                if (!enemyPositions.ContainsKey(coords[i]))
                {
                    enemyPositions.Add(coords[i], new Dictionary<int, Enemy>());
                }
            }
        }
    }
    public void Move((int, int) oldPosition, (int, int) newPosition, Enemy enemy)
    {
        enemyPositions[oldPosition].Remove(enemy.instanceId);
        enemyPositions[newPosition].Add(enemy.instanceId, enemy);
    }
    public void RemoveEnemy((int, int) location, Enemy enemy)
    {
        enemyPositions[location].Remove(enemy.instanceId);
        spawner.EnemyDeath(enemy);
    }
    public List<Enemy> GetEnemiesForProjectile((int, int) projectileLocation, int serachRange)
    {
        List<Enemy> enemies = new List<Enemy>();
        for (int i = -serachRange; i < serachRange+1; i++)
        {
            for (int j = -serachRange; j < serachRange+1; j++)
            {
                if (enemyPositions.ContainsKey((projectileLocation.Item1 + i, projectileLocation.Item2 + j)))
                {
                    foreach (Enemy enemy in enemyPositions[(projectileLocation.Item1 + i, projectileLocation.Item2 + j)].Values)
                    {
                        enemies.Add(enemy);
                    }
                }
            }
        }
        return enemies;
    }

    public Enemy EnemyInSquare((int, int) location)
    {
        if (enemyPositions[location].Count > 0)
        {
            foreach (Enemy enemy in enemyPositions[location].Values)
            {
                return enemy;
            }
        }
        return null;
    }
    private IEnumerator PrintFps()
    {
        print(1 / Time.deltaTime);
        yield return new WaitForSeconds(1);
        StartCoroutine(PrintFps());
    }
}
