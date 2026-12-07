using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Bullet : MonoBehaviour
{
    public Tower tower;
    public float bore, damagePerUnit;
    public int bitsOnHit, bitsOnKill;
    private List<Enemy> enemyList = new List<Enemy>();
    private EnemyPositions enemyPositions;
    private (int, int) location;
    private Vector3 moveDirection;
    private float speed; //24 is speed cap, unless want to add more checks
    private int pierce = 1, chainShots = 0;
    private int lastTarget, searchRange = 1, chainSearchRange = 8;
    private float damage, knockback;
    [SerializeField] private GameObject chainShot;
    private Vector3 spawn;
    public Bullet Shoot(Transform target, EnemyPositions enemyPositions, float damage, float knockback, float speed, int pierce, int chainShots, float spread)
    {
        moveDirection = (target.position - transform.position) / (target.position - transform.position).magnitude;
        moveDirection = DirectionSpread(moveDirection, spread);
        moveDirection *= speed / 50f;
        this.enemyPositions = enemyPositions;
        this.damage = damage;
        this.knockback = knockback;
        this.speed = speed;
        this.pierce = pierce;
        this.chainShots = chainShots;

        transform.SetParent(null);

        spawn = transform.position;

        return this;
    }
    private Vector3 DirectionSpread(Vector3 direction, float spread)
    {
        if (spread == 0)
        {
            return direction;
        }
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle += Random.Range(-spread, spread);
        angle *= Mathf.Deg2Rad;
        return new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0);
    }
    public Bullet SetLastTarget(int target)
    {
        lastTarget = target;
        return this;
    }
    public Bullet SetPosition(Vector3 position) 
    { 
        transform.position = position;
        return this;
    }

    public void KillEffects()
    {
        tower.KillSkills();
    }

    private void FixedUpdate()
    {
        (int, int) tempLocation = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
        if (tempLocation != location)
        {
            location = tempLocation;
            enemyList = enemyPositions.GetEnemiesForProjectile(location, searchRange);
        }
        Vector3 midPosition = transform.position/2;
        transform.position += moveDirection;
        midPosition += transform.position/2;
        //check for out of bounds
        if (transform.position.magnitude > 12)
        {
            Destroy(gameObject);
        }

        foreach (Enemy enemy in enemyList)
        {
            if (enemy != null)
            {
                //midPosition part checks if wouldve hit halfway
                //also does full bullet scale, so can miss a little bit but still hit
                if ((enemy.transform.position - transform.position).magnitude <= (enemy.transform.localScale.x/2) + transform.localScale.x || (enemy.transform.position - midPosition).magnitude <= (enemy.transform.localScale.x/2) + transform.localScale.x)
                {
                    //hit
                    if (enemy.instanceId != lastTarget) //to not pierce the same target
                    {
                        lastTarget = enemy.instanceId;

                        damage *= 1 + (damagePerUnit * (transform.position - spawn).magnitude * 4);

                        enemy.Damage(damage, this);
                        enemy.Knockback(knockback);

                        damage *= bore;
                        pierce--;
                        if (chainShots > 0)
                        {
                            //initially would shoot 1 projectile for each chainShot, now just shoots 1, and continuously chains
                            //int shotsLeft = chainShots;
                            foreach (Enemy chainTarget in enemyPositions.GetEnemiesForProjectile(location, chainSearchRange))
                            {
                                if (chainTarget.instanceId != lastTarget)
                                {
                                    //chain shots dont knockback
                                    Bullet chainBullet = Instantiate(chainShot, null).GetComponent<Bullet>().SetPosition(transform.position).Shoot(chainTarget.transform, enemyPositions, damage, 0, speed, 1, chainShots-1, 0).SetLastTarget(lastTarget);
                                    chainBullet.tower = tower;
                                    chainBullet.bitsOnHit = bitsOnHit;
                                    chainBullet.bitsOnKill = bitsOnKill;
                                    //shotsLeft--;
                                    //if (shotsLeft <= 0)
                                    //{
                                    break;
                                    //}
                                }
                            }
                        }
                        damage /= 1 + (damagePerUnit * (transform.position - spawn).magnitude * 4);
                        if (pierce == 0)
                        {
                            Destroy(gameObject);
                            break;
                        }
                    }
                }
            }
        }
    }
}
