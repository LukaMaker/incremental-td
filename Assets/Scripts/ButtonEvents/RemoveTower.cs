using UnityEngine;

public class RemoveTower : ButtonEvent
{
    public ButtonSpawnTower spawn;
    public TowerControl towerControl;
    public int id;
    public (int, int) location;
    public override void Click()
    {
        towerControl.towerCounts[id]++;
        towerControl.RemoveTower(location);
        spawn.enabled = false;
        spawn.enabled = true;
        
        GameSettings.instance.PlaySound(GameSettings.instance.towerPick, 0.1f);
        Destroy(gameObject);
    }

    public override void ResetButton()
    {
        return;
    }
}
