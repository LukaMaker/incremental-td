using UnityEngine;

public class UpgradeTower : MonoBehaviour
{
    public void Upgrade(UpgradeStorage upgradeStorage)
    {
        Tower tower = GetComponent<Tower>();
        int id = tower.id;

        tower.attackDamage += upgradeStorage.damage1flat[id] + (upgradeStorage.damage01flat[id] * 0.1f);
        tower.attackDamage *= (1 + upgradeStorage.attack10[id] * 0.1f + upgradeStorage.attack10mult[id] * 0.1f);
        tower.attackDamage *= 1 + upgradeStorage.sniper[id];

        tower.range = Mathf.RoundToInt(tower.range + upgradeStorage.range1flat[id]);
        tower.range = Mathf.RoundToInt(tower.range * (1 + upgradeStorage.range5mult[id] * 0.05f));
        tower.range = Mathf.RoundToInt(tower.range * (1 + upgradeStorage.speedrange10overall[id] * 0.1f));

        tower.projectileCount += upgradeStorage.projectilecount[id];

        tower.attackSpeed += (upgradeStorage.speed01flat[id] * 0.1f);
        tower.attackSpeed *= (1 + upgradeStorage.speed20mult[id] * 0.2f);
        tower.attackSpeed *= (1 + (upgradeStorage.speed5multbigspread[id] * 4));
        tower.attackSpeed *= (1 + upgradeStorage.speed15overall * 0.03f);
        tower.attackSpeed *= (1 + upgradeStorage.speedrange10overall[id] * 0.1f);

        tower.knockback += upgradeStorage.knockback1flat[id];

        tower.bulletSpread += upgradeStorage.speed5multbigspread[id] * 50;
        tower.bulletSpread *= (1 - (upgradeStorage.spread10mult[id] * 0.1f));
        tower.bulletSpread *= 1 - (upgradeStorage.sniper[id] * 0.99f);

        tower.bulletPierce += upgradeStorage.pierce[id];

        tower.bulletSpeed *= 1 + upgradeStorage.sniper[id];

        tower.bulletChain += upgradeStorage.chainshots[id];

        tower.bore = 1 + (upgradeStorage.bore[id] * 0.05f);
        tower.damagePerUnit = 0.05f * upgradeStorage.damage5range[id];
        tower.flatDamagePerKill = upgradeStorage.killdamage[id];

        tower.bitsOnHit = 0 + upgradeStorage.bitonhit1plus[id];
        tower.bitsOnKill = 0 + upgradeStorage.bitonkill5plus[id];
        Destroy(this);
    }
}
