using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pulse : MonoBehaviour
{
    public (int, int) location;
    private Tower tower;
    private EnemyPositions enemyPositions;
    public int bitsOnKill;
    private float damage, range, knockback;
    private List<Enemy> enemyList = new List<Enemy>();

    public Pulse Initialize(Tower t, EnemyPositions e, float damage, float range, float knockback)
    {
        location = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
        this.tower = t;
        this.enemyPositions = e;
        this.damage = damage;
        this.range = range;
        this.knockback = knockback;
        StartCoroutine(Expand());
        return this;
    }
    private IEnumerator Expand()
    {
        for (int i = 0; i < 10; i++)
        {
            transform.localScale = Vector3.one * range * i / 10f;
            yield return new WaitForFixedUpdate();
        }
        //do enemylist here
        enemyList = enemyPositions.GetEnemiesForProjectile(location, Mathf.RoundToInt(range));

        Damage();

        yield return new WaitForSeconds(0.1f);
        Destroy(gameObject);
    }
    private void Damage()
    {
        foreach (Enemy enemy in enemyList)
        {
            enemy.DamageP(damage, this);
            enemy.Knockback(knockback);
        }
        
    }

    public void KillEffects()
    {
        tower.KillSkills();
    }
}
