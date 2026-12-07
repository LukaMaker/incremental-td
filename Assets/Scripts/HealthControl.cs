using UnityEngine;
using UnityEngine.UI;

public class HealthControl : MonoBehaviour
{
    [SerializeField] private float baseHp = 10, maxHp, curHp;
    [SerializeField] private Image fill;
    private bool lost = false;
    private UpgradeStorage upgradeStorage;
    private EnemySpawner enemySpawner;

    private float flatThorns = 0;
    //for enemies
    public float speedMult = 1, overallDamageMult = 1;
    private void Start()
    {
        if (FindAnyObjectByType<EnemySpawner>())
        {
            enemySpawner = FindAnyObjectByType<EnemySpawner>();
        }
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();

        maxHp = GetMaxHealth();
        curHp = maxHp;

        flatThorns += upgradeStorage.thorns01flat * 0.1f;

        speedMult *= (1 - 0.04f * upgradeStorage.slow20overall);
        speedMult *= (1 - 0.1f * upgradeStorage.slow10overall);

        overallDamageMult *= (1 + upgradeStorage.damage20overall * 0.04f);
    }
    public float GetMaxHealth()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        float hp = baseHp;
        hp += upgradeStorage.health1plus * 1 + upgradeStorage.health5plus * 5;
        return hp;
    }
    public float GetHealth()
    {
        return maxHp;
    }
    public void TakeDamage(float damage, Enemy enemy)
    {
        curHp -= damage;
        fill.fillAmount = curHp / maxHp;
        enemy.Damage(flatThorns, null);
        if (curHp < 0)
        {
            Lose();
        }
    }
    public void GainBits(int amount)
    {
        enemySpawner.AddBits(amount);
    }
    public void Lose()
    {
        if (!lost)
        {
            lost = true;
            FindAnyObjectByType<EnemySpawner>().PostGameScreen(false);
        }
    }
}
