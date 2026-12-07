using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class Enemy : MonoBehaviour
{
    public int instanceId;
    [SerializeField] private bool canTurn;
    [SerializeField] private float startAngle;
    private EnemyPositions enemyPositions;
    private HealthControl healthControl;
    private float baseDistance, overallDamageMult = 1;
    [SerializeField] private Path path;
    private Vector3 nextPoint, curDirection;
    [SerializeField] private float speed, speedMult = 1, knockSpeedMult = 1, maxHp, hp, damage, damageMult, knockbackResist, bitDrop, bitMult = 1; //speed is in units / fixed frame
    private bool moving = false, attacking = false, dead = false;
    private Vector3 pointDist;
    private (int, int) oldPosition, newPosition;
    private SpriteRenderer spriteRenderer;
    private Color def;
    [SerializeField] private GameObject bit;

    [SerializeField] private Image fill;
    [SerializeField] private Color damageFlash;
    [SerializeField] private Color[] colourTiers = new Color[10];
    [SerializeField] private float[] hpTiers = new float[10];
    [SerializeField] private float[] damageTiers = new float[10];
    [SerializeField] private float[] speedTiers = new float[10];
    [SerializeField] private float[] knockbackTiers = new float[10];
    [SerializeField] private float[] bitTiers = new float[10];
    private int tier;
    private void Awake()
    {
        instanceId = transform.GetInstanceID();
    }
    public Enemy SetPath(Path path, HealthControl healthControl, EnemyPositions enemyPositions, int tier)
    { 
        this.path = path; 
        this.healthControl = healthControl;
        this.enemyPositions = enemyPositions;
        SetTier(tier);
        ApplyDebuffs();
        return this;
    }
    private void ApplyDebuffs() //debuffs are stored in HealthControl
    {
        overallDamageMult = healthControl.overallDamageMult;
        speed *= healthControl.speedMult;
    }
    private void SetTier(int tier)
    {
        //changes the raw stats, multipliers are saved for debuffs
        maxHp *= hpTiers[tier];
        hp = maxHp;
        damage *= damageTiers[tier];
        speed *= speedTiers[tier];
        knockbackResist *= knockbackTiers[tier];
        bitDrop *= bitTiers[tier];

        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.color = colourTiers[tier];
        fill.color = colourTiers[tier];
        def = spriteRenderer.color;

        this.tier = tier;
    }
    public void StartPathing()
    {
        moving = true;
        baseDistance = path.MaxDistance();
        nextPoint = path.GetNextPoint(baseDistance);
        transform.position = path.GetStartPosition();
        curDirection = new Vector3(nextPoint.x - transform.position.x, nextPoint.y - transform.position.y, 0);
        curDirection /= curDirection.magnitude;
        oldPosition = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
        //turn
        if (canTurn)
        {
            transform.eulerAngles = Vector3.forward * (startAngle + Mathf.Rad2Deg * Mathf.Atan2(curDirection.y, curDirection.x));
        }
    }
    private void FixedUpdate()
    {
        if (!moving)
        {
            return;
        }
        if (knockSpeedMult < 1)
        {
            knockSpeedMult += 0.025f * speedMult;
            if (knockSpeedMult >= 0)
            {
                nextPoint = path.GetNextPoint(baseDistance);
                curDirection = new Vector3(nextPoint.x - transform.position.x, nextPoint.y - transform.position.y, 0);
                if (curDirection.magnitude != 0)
                {
                    curDirection /= curDirection.magnitude;
                }
            }
        }

        transform.position += curDirection * speed * speedMult * Mathf.Abs(knockSpeedMult);
        baseDistance -= speed * speedMult * knockSpeedMult;
        pointDist = nextPoint - transform.position;
        if (pointDist.magnitude != 0)
        {
            pointDist /= pointDist.magnitude;
        }
        if (!(pointDist == curDirection) || pointDist == Vector3.zero)
        {
            // get next point
            float overShoot = nextPoint.x - transform.position.x + nextPoint.y - transform.position.y;
            transform.position = nextPoint;
            if (knockSpeedMult >= 0)
            {
                nextPoint = path.GetNextPoint(baseDistance);
            } else
            {
                nextPoint = path.GetLastPoint(baseDistance);
            }
            curDirection = new Vector3(nextPoint.x - transform.position.x, nextPoint.y - transform.position.y, 0);
            if (curDirection.magnitude != 0)
            {
                curDirection /= curDirection.magnitude;
                transform.position += curDirection * overShoot;
            }
            //turn
            if (canTurn)
            {
                transform.eulerAngles = Vector3.forward * (startAngle + Mathf.Rad2Deg * Mathf.Atan2(curDirection.y, curDirection.x));
            }
        }
        //update grid position after turn
        newPosition = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
        if (newPosition != oldPosition)
        {
            enemyPositions.Move(oldPosition, newPosition, this);
            oldPosition = newPosition;
        }

        if (baseDistance <= (0.8f + (transform.localScale.x / 2))) //if within range
        {
            //start attacking
            if (!attacking)
            {
                //update grid position for attacking
                newPosition = (Mathf.RoundToInt(transform.position.x * 4), Mathf.RoundToInt(transform.position.y * 4));
                if (newPosition != oldPosition)
                {
                    enemyPositions.Move(oldPosition, newPosition, this);
                    oldPosition = newPosition;
                }
                StartCoroutine(Attack());
            }
            moving = false;
        }
    }
    private IEnumerator Attack()
    {
        attacking = true;
        healthControl.TakeDamage(damage * damageMult, this);
        yield return new WaitForSeconds(1);
        attacking = false;
        if (!moving)
        {
            StartCoroutine(Attack());
        }
    }
    public void Damage(float damage, Bullet bullet)
    {
        StartCoroutine(DamageFlash());
        damage *= overallDamageMult;

        if (bullet)
        {
            healthControl.GainBits(bullet.bitsOnHit);
        }

        hp -= damage;
        fill.fillAmount = hp / maxHp;
        if (hp <= 0)
        {
            if (bullet != null)
            {
                healthControl.GainBits(bullet.bitsOnKill);
                bullet.KillEffects();
            }
            Death();
        }
    }
    public void DamageP(float damage, Pulse pulse)
    {
        StartCoroutine(DamageFlash());
        damage *= overallDamageMult;

        hp -= damage;
        fill.fillAmount = hp / maxHp;
        if (hp <= 0)
        {
            if (pulse != null)
            {
                healthControl.GainBits(pulse.bitsOnKill);
                pulse.KillEffects();
            }
            Death();
        }
    }
    private IEnumerator DamageFlash()
    {
        spriteRenderer.color = damageFlash;
        fill.color = damageFlash;
        yield return new WaitForSeconds(0.04f);
        spriteRenderer.color = def;
        fill.color = def;
    }
    public int GetBits()
    {
        return Mathf.RoundToInt(bitDrop * bitMult);
    }
    public void Death()
    {
        if (!dead)
        {
            dead = true;
            for (int i = 0; i < 10; i++)
            {
                Bit b = Instantiate(bit, transform.position, Quaternion.identity, transform).GetComponent<Bit>();
                b.transform.SetParent(null);
                b.on = true;
                b.moveVector = new Vector3(Random.Range(-2f, 2f), Random.Range(-2f, 2f), 0);
                b.dieTime = Time.time + 2.5f;
                b.alphaPerSecond = 0.4f;
                b.color = colourTiers[tier];
            }
            enemyPositions.RemoveEnemy(newPosition, this);
            Destroy(gameObject);
        }
    }
    public void Knockback(float amount)
    {
        moving = true;
        knockSpeedMult = 1 - (amount * knockbackResist);
        if (knockSpeedMult < 0) { 
            nextPoint = path.GetLastPoint(baseDistance);
            curDirection = new Vector3(nextPoint.x - transform.position.x, nextPoint.y - transform.position.y, 0);
            if (curDirection.magnitude != 0)
            {
                curDirection /= curDirection.magnitude;
            }
        }
    }
}
