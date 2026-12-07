using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TowerControl : MonoBehaviour
{
    private UpgradeStorage upgradeStorage;
    private Dictionary<(int, int), Tower> towers = new Dictionary<(int, int), Tower>(); //0-square, 1-triangle, 2-circle, 3-hexagon
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private EnemyPositions enemyPositions;
    public int[] towerCounts = new int[4];
    public GameObject square, triangle, circle, hexagon;

    private void Awake()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        towerCounts[0] = upgradeStorage.GetTowers(0);
        towerCounts[1] = upgradeStorage.GetTowers(1);
        towerCounts[2] = upgradeStorage.GetTowers(2);
        towerCounts[3] = upgradeStorage.GetTowers(3);
    }
    public void PlaceTower((int, int) coordinates, Tower placedTower)
    {
        towers[coordinates] = placedTower;
    }
    public void RemoveTower((int, int) coordinates)
    {
        towers.Remove(coordinates);
    }

    public List<(int, int)> TakenSpots()
    {
        List<(int, int)> taken = new List<(int, int)> ();
        foreach ((int, int) location in towers.Keys)
        {
            for (int i = -1; i < 2; i++)
            {
                for (int j = -1; j < 2; j++)
                {
                    taken.Add((location.Item1 + i, location.Item2 + j));
                }
            }
        }
        return taken;
    }
    public void TurnOffLights()
    {
        foreach (Tower t in towers.Values)
        {
            t.GetComponent<Image>().enabled = false;
        }
    }
    public void ActivateTowers()
    {
        foreach (Tower tower in towers.Values)
        {
            Destroy(tower.GetComponent<PlacementMode>());
            Destroy(tower.GetComponent<ButtonShowDescription>());
            Destroy(tower.GetComponent<RemoveTower>());
            Destroy(tower.GetComponent<MoveTower>());
            tower.InitializeTower(spawner.GetActivePaths(), enemyPositions);
        }
    }
}
