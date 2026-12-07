using TMPro;
using UnityEngine;

public class ButtonStartWave : ButtonEvent
{
    public EnemySpawner enemySpawner;
    public TowerControl towerControl;
    public int wave;
    public override void Click()
    {
        towerControl.ActivateTowers();
        enemySpawner.StartWave(wave);
        GameSettings.instance.CombatMusic(wave);
    }

    public override void ResetButton()
    {
        return;
    }
}
