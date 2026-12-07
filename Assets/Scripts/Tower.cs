using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Tower : MonoBehaviour
{
    public int id; //0-3
    public bool isHexagon, changeDirection;
    public Transform[] hexagonCorners;
    public float startAngle;

    [SerializeField] private GameObject bullet, pulse;
    private EnemyPositions enemyPositions;
    public float attackSpeed, attackDamage, knockback, bulletSpeed, bulletSpread; //bulletSpread in degrees, from middle out (total is 2x)
    public int range, bulletPierce, bulletChain, projectileCount; //range is in grid units (normal unit * 4)
    public float pulseDamage, pulseCooldown, pulseKnockback;
    public int successivePulses, pulseRange; //0.5 seconds between successive pulses, cooldown starts after last pulse
    public int bitsOnHit, bitsOnKill;
    private List<(int, int)> targetGrid, pulseGrid;
    private Enemy target;
    [SerializeField] private Image fill;
    //skill stuff
    public float bore, damagePerUnit, flatDamagePerKill;

    public void InitializeTower(List<Path> pathArray, EnemyPositions enemyPositions)
    {
        this.enemyPositions = enemyPositions;
        InitializeTargetGrid(pathArray);
        StartCoroutine(Attack());
        if (successivePulses != 0)
        {
            StartCoroutine(PulseAttack());
        }
    }
    private void InitializeTargetGrid(List<Path> paths)
    {
        targetGrid = new List<(int, int)>();
        pulseGrid = new List<(int, int)>();
        (int, int) towerCoord = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
        foreach (Path path in paths)
        {
            foreach ((int, int) coord in path.GetCoordinateList())
            {
                if (new Vector2(towerCoord.Item1 - coord.Item1, towerCoord.Item2 - coord.Item2).magnitude < range) //if grid within range
                {
                    if (targetGrid.Count == 0)
                    {
                        targetGrid.Add(coord);
                    }
                    bool added = false;
                    for (int i = 0; i < targetGrid.Count; i++)
                    {
                        if (Mathf.Sqrt(Mathf.Pow(coord.Item1, 2) +  Mathf.Pow(coord.Item2, 2)) < Mathf.Sqrt(Mathf.Pow(targetGrid[i].Item1, 2) + Mathf.Pow(targetGrid[i].Item2, 2)))
                        {
                            targetGrid.Insert(i, coord);
                            added = true;
                            break;
                        }
                    }
                    if (!added)
                    {
                        targetGrid.Add(coord);
                    }
                }
                if (new Vector2(towerCoord.Item1 - coord.Item1, towerCoord.Item2 - coord.Item2).magnitude < pulseRange) //if grid within range
                {
                    pulseGrid.Add(coord);
                }
            }
        }
    }
    public void KillSkills()
    {
        attackDamage += flatDamagePerKill;
    }
    private IEnumerator Attack()
    {
        if (isHexagon)
        {
            int shots = projectileCount;
            while (shots > 0)
            {
                foreach (Transform t in hexagonCorners)
                {
                    Bullet curBullet =  Instantiate(bullet, transform).GetComponent<Bullet>().Shoot(t, enemyPositions, attackDamage, knockback, bulletSpeed, bulletPierce, bulletChain, bulletSpread);
                    curBullet.tower = this;
                    curBullet.bore = bore;
                    curBullet.damagePerUnit = damagePerUnit; 
                    curBullet.bitsOnHit = bitsOnHit;
                    curBullet.bitsOnKill = bitsOnKill;
                    shots--;
                    if (shots <= 0)
                    {
                        break;
                    }
                }
            }
            fill.fillAmount = 0;
            float time = 0;
            while (time < 1 / attackSpeed)
            {
                time += Time.deltaTime;
                fill.fillAmount = time * attackSpeed;
                yield return null;
            }
            fill.fillAmount = 1;
        }
        else
        {
            foreach ((int, int) coord in targetGrid)
            {
                target = enemyPositions.EnemyInSquare(coord);
                if (target != null)
                {
                    if (changeDirection)
                    {
                        transform.eulerAngles = Vector3.forward * (startAngle + Mathf.Rad2Deg * Mathf.Atan2(target.transform.position.y - transform.position.y, target.transform.position.x - transform.position.x));
                    }
                    for (int i = 0; i < projectileCount; i++)
                    {
                        Bullet curBullet = Instantiate(bullet, transform).GetComponent<Bullet>().Shoot(target.transform, enemyPositions, attackDamage, knockback, bulletSpeed, bulletPierce, bulletChain, bulletSpread);
                        curBullet.tower = this;
                        curBullet.bore = bore;
                        curBullet.damagePerUnit = damagePerUnit;
                        curBullet.bitsOnHit = bitsOnHit;
                        curBullet.bitsOnKill = bitsOnKill;
                    }
                    break;
                }
            }
            if (target == null)
            {
                yield return null;
            }
            else
            {
                GameSettings.instance.PlaySound(GameSettings.instance.shootSound, 0.2f);
                fill.fillAmount = 0;
                float time = 0;
                while (time < 1 / attackSpeed)
                {
                    time += Time.deltaTime;
                    fill.fillAmount = time * attackSpeed;
                    yield return null;
                }
                fill.fillAmount = 1;
            }
        }
        StartCoroutine(Attack());
    }
    private IEnumerator PulseAttack()
    {
        bool doPulse = false;
        foreach ((int, int) coord in pulseGrid)
        {
            if (enemyPositions.EnemyInSquare(coord) != null)
            {
                doPulse = true;
                break;
            }
        }
        if (!doPulse)
        {
            yield return new WaitForSeconds(0.05f);
            StartCoroutine(PulseAttack());
        } else
        {
            for (int i = 0; i < successivePulses; i++)
            {
                Pulse curPulse = Instantiate(pulse, transform).GetComponent<Pulse>().Initialize(this, enemyPositions, pulseDamage, pulseRange, pulseKnockback);
                curPulse.bitsOnKill = bitsOnKill;
                yield return new WaitForSeconds(0.5f);
            }


            yield return new WaitForSeconds(pulseCooldown);
            StartCoroutine(PulseAttack());
        }
    }
}
