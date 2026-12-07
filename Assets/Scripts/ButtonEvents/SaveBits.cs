using UnityEngine;

public class SaveBits : ButtonEvent
{
    private UpgradeStorage upgradeStorage;
    private EnemySpawner spawner;

    public override void Click()
    {
        upgradeStorage.AddBits(spawner.GetBits());
    }

    public override void ResetButton()
    {
        return;
    }

    void Start()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        spawner = FindAnyObjectByType<EnemySpawner>();
    }
}
