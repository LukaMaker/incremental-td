using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSpawnTower : ButtonEvent
{
    [SerializeField] private TextMeshProUGUI towerCount;
    [SerializeField] private GameObject arc, placementDescription, towerDescription, overlay, towerPlacement;
    [SerializeField] private EnemySpawner spawner;
    [SerializeField] private TowerControl towerControl;
    [SerializeField] private Transform towerHolder;
    public GameObject tower;
    private UpgradeStorage upgradeStorage;
    private void Start()
    {
        towerCount.text = towerControl.towerCounts[tower.GetComponent<Tower>().id].ToString();
        if (towerControl.towerCounts[tower.GetComponent<Tower>().id] <= 0)
        {
            GetComponent<ButtonControl>().enabled = false;
            foreach (Image im in GetComponentsInChildren<Image>())
            {
                im.color = new Vector4(1, 1, 1, 0.4f);
            }
        }
        else
        {
            GetComponent<ButtonControl>().enabled = true;
            foreach (Image im in GetComponentsInChildren<Image>())
            {
                im.color = new Vector4(1, 1, 1, 1);
            }
        }
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
    }
    public override void Click()
    {
        if (towerControl.towerCounts[tower.GetComponent<Tower>().id] > 0)
        {
            GameObject curTower = Instantiate(tower, towerHolder);
            curTower.AddComponent<UpgradeTower>().Upgrade(upgradeStorage);
            curTower.AddComponent<PlacementMode>().Initialize(spawner, arc, placementDescription, towerDescription.transform, overlay, towerPlacement, towerControl);
            curTower.GetComponent<PlacementMode>().spawn = this;
        }
    }
    private void OnEnable()
    {
        towerCount.text = towerControl.towerCounts[tower.GetComponent<Tower>().id].ToString();
        if (towerControl.towerCounts[tower.GetComponent<Tower>().id] <= 0)
        {
            GetComponent<ButtonControl>().enabled = false;
            foreach (Image im in GetComponentsInChildren<Image>())
            {
                im.color = new Vector4(1, 1, 1, 0.4f);
            }
        } else
        {
            GetComponent<ButtonControl>().enabled = true;
            foreach (Image im in GetComponentsInChildren<Image>())
            {
                im.color = new Vector4(1, 1, 1, 1);
            }
        }
    }

    public override void ResetButton()
    {
        return;
    }
}
