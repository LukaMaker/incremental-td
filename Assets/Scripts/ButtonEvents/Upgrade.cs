using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class ShownStats
{
    public bool squares;
    public bool triangles;
    public bool circles;
    public bool hexagons;
    public bool baseHealth;
    [Space (10)]
    public bool attackDamageShow;
    public bool rangeShow;
    public bool projectileCountShow;
    public bool attackSpeedShow;
    public bool knockbackShow;
    public bool bulletSpreadShow;
    public bool bulletPierceShow;
    public bool bulletSpeedShow;
}
public class Upgrade : ButtonEvent
{
    [System.NonSerialized] public bool canBuy = true;
    [SerializeField] private Image greyOut;
    [SerializeField] private List<ButtonControl> successorSkills = new List<ButtonControl>();
    public int maxUpgrade, towerId;
    [SerializeField] private TextMeshProUGUI skillDescription, changesDescription, skillCost;
    [SerializeField] private Transform statChangesBox, descBox, descCanvas;
    [SerializeField] private string baseDescription, skillName;
    [SerializeField] private List<float> descNumberValues = new List<float>();
    [SerializeField] private int[] cost;
    private UpgradeStorage upgradeStorage;
    [SerializeField] private GameObject lineFlat, lineDiag;
    private List<GameObject> lines = new List<GameObject>();

    public ShownStats shownStats;
    public bool MaxedOut()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        return (upgradeStorage.GetCountByName(skillName, towerId) == maxUpgrade);
    }
    public bool IsEmpty()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        return (upgradeStorage.GetCountByName(skillName, towerId) == 0);
    }
    public override void Click()
    {
        //check cost first
        int curCount = upgradeStorage.GetCountByName(skillName, towerId);
        if (curCount < maxUpgrade )
        {
            if (canBuy && cost[curCount] <= upgradeStorage.bits)
            {
                skillDescription.GetComponent<TextWriter>().doneWriting = true;
                changesDescription.GetComponent<TextWriter>().doneWriting = true;
                skillCost.GetComponent<TextWriter>().doneWriting = true;
                upgradeStorage.AddPoint(skillName, towerId);
                upgradeStorage.AddBits(-cost[curCount]); //saves when adding bits
                UpdateSkill();
                foreach (ButtonControl button in successorSkills) //need to check if button isnt maxed first
                {
                    UnlockSkill(button);
                    if (!button.GetComponent<Upgrade>().MaxedOut())
                    {
                        if (button.GetComponent<Upgrade>().IsEmpty())
                        {
                            button.GetComponent<Image>().color = new Vector4(1, 1, 1, 1);
                            button.on = true;
                        } else
                        {
                            button.GetComponent<Image>().color = new Vector4(1, 0.7f, 0, 1);
                            button.on = true;
                        }
                        button.GetComponent<Upgrade>().canBuy = true;
                    }
                }
                //if maxed turn green
                if (MaxedOut())
                {
                    GetComponent<Image>().color = new Vector4(0.5f, 1, 0.5f, 1);
                    GetComponent<ButtonControl>().enabled = false;
                    GetComponent<ButtonControl>().enabled = true;
                    GetComponent<ButtonControl>().RemoveLeftClick();
                }
                else if (IsEmpty())
                {
                    print("empty");
                    GetComponent<Image>().color = new Vector4(1, 1, 0, 1);
                    GetComponent<ButtonControl>().on = true;
                }
                else
                {
                    GetComponent<Image>().color = new Vector4(1, 0.7f, 0, 1);
                    GetComponent<ButtonControl>().on = true;
                }
                if (curCount < cost.Length && !MaxedOut())
                {
                    if (cost[curCount] > upgradeStorage.bits)
                    {
                        greyOut.enabled = true;
                    }
                }

                FindAnyObjectByType<SkillTree>().RefreshSkills(GetComponent<ButtonControl>());
            }
        }
        
    }

    public override void ResetButton()
    {
        return;
    }

    void Start()
    {
        GetComponent<ButtonControl>().on = true;
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        UpdateSkill();
        if (upgradeStorage.GetCountByName(skillName, towerId) > 0) //if has been upgraded at all
        {
            skillDescription.GetComponent<TextWriter>().doneWriting = true;
            changesDescription.GetComponent<TextWriter>().doneWriting = true;
            skillCost.GetComponent<TextWriter>().doneWriting = true;
            if (MaxedOut()) //if maxed turn green
            {
                GetComponent<Image>().color = new Vector4(0.5f, 1, 0.5f, 1);
                GetComponent<ButtonControl>().RemoveLeftClick();
            } else
            {
                GetComponent<Image>().color = new Vector4(1, 0.7f, 0, 1);
                GetComponent<ButtonControl>().on = true;
            }
            foreach (ButtonControl button in successorSkills)
            {
                UnlockSkill(button);
                if (!button.transform.GetComponent<Upgrade>().MaxedOut()) //if not maxed
                {
                    if (button.GetComponent<Upgrade>().IsEmpty())
                    {
                        button.GetComponent<Image>().color = new Vector4(1, 1, 1, 1);
                        button.on = true;
                    }
                    else
                    {
                        button.GetComponent<Image>().color = new Vector4(1, 0.7f, 0, 1);
                        button.on = true;
                    }
                    button.GetComponent<Upgrade>().canBuy = true;
                }
            }
        } else
        {
            for (int i = 0; i < 4; i++)
            {
                if (transform.parent.name == "GeneralSkills") //otherwise will show next skills if other tower is bought
                {
                    break;
                }
                if (upgradeStorage.GetCountByName(skillName, i) > 0)
                {
                    foreach (ButtonControl button in successorSkills)
                    {
                        UnlockSkill(button);
                        button.GetComponent<Image>().color = new Vector4(0.2f, 0.2f, 0.2f, 1);
                        button.GetComponent<Upgrade>().canBuy = false;
                    }
                    break;
                }
            }
        }

        int curCount = upgradeStorage.GetCountByName(skillName, towerId);
        if (curCount < cost.Length && !MaxedOut())
        {
            if (cost[curCount] > upgradeStorage.bits)
            {
                greyOut.enabled = true;
            }
        }
    }
    public void UpdateSkill()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        string description = baseDescription;
        if (upgradeStorage.GetCountByName(skillName, towerId) < descNumberValues.Count)
        {
            description = description.Replace("<N1>", descNumberValues[upgradeStorage.GetCountByName(skillName, towerId)].ToString() + "-><color=#4F4>" + descNumberValues[upgradeStorage.GetCountByName(skillName, towerId) + 1].ToString() + "</color>");
        } else if (descNumberValues.Count > 0)
        {
            description = description.Replace("<N1>", descNumberValues[upgradeStorage.GetCountByName(skillName, towerId)].ToString());
        }
        skillDescription.text = description + " (" + upgradeStorage.GetCountByName(skillName, towerId) + "/" + maxUpgrade + ")";
        skillDescription.GetComponent<TextWriter>().Initialize();
        skillDescription.GetComponent<TextWriter>().ResetText();

        UpdateChangesText();
        changesDescription.GetComponent<TextWriter>().Initialize();
        changesDescription.GetComponent<TextWriter>().ResetText();

        int curCount = upgradeStorage.GetCountByName(skillName, towerId);
        if (curCount < cost.Length)
        {
            if (cost[curCount] > upgradeStorage.bits)
            {
                skillCost.text = "<color=#F44>" + upgradeStorage.bits + " / " + cost[curCount] + " BITS";
                skillCost.GetComponent<TextWriter>().Initialize();
                skillCost.GetComponent<TextWriter>().ResetText();
            } else
            {
                skillCost.text = "<color=#4F4>" + upgradeStorage.bits + " / " + cost[curCount] + " BITS";
                skillCost.GetComponent<TextWriter>().Initialize();
                skillCost.GetComponent<TextWriter>().ResetText();
            }
        }
        else
        {
            skillCost.text = "<color=#4F4>FULLY UPGRADED";
            skillCost.GetComponent<TextWriter>().Initialize();
            skillCost.GetComponent<TextWriter>().ResetText();
        }
        if (curCount < cost.Length && !MaxedOut())
        {
            if (cost[curCount] > upgradeStorage.bits)
            {
                greyOut.enabled = true;
            }
        }
    }
    private void UpdateChangesText()
    {
        bool maxed = MaxedOut();
        if (towerId == 0)
        {
            changesDescription.text = "SQUARE\n";
        } else if (towerId == 1)
        {
            changesDescription.text = "TRIANGLE\n";
        }
        else if(towerId == 2)
        {
            changesDescription.text = "CIRCLE\n";
        }
        else if(towerId == 3)
        {
            changesDescription.text = "HEXAGON\n";
        }
        int oldSquare = upgradeStorage.GetTowers(0), oldTriangle = upgradeStorage.GetTowers(1), oldCircle = upgradeStorage.GetTowers(2), oldHexagon = upgradeStorage.GetTowers(3);
        GameObject oldTower = Instantiate(GameSettings.instance.towers[towerId]);
        oldTower.AddComponent<UpgradeTower>().Upgrade(upgradeStorage);

        HealthControl beforeBase = Instantiate(new GameObject()).AddComponent<HealthControl>();
        float beforeHp = beforeBase.GetMaxHealth();
        upgradeStorage.AddPoint(skillName, towerId);
        HealthControl afterBase = Instantiate(new GameObject()).AddComponent<HealthControl>();
        float afterHp = afterBase.GetMaxHealth();

        GameObject afterTower = Instantiate(GameSettings.instance.towers[towerId]);
        afterTower.AddComponent<UpgradeTower>().Upgrade(upgradeStorage);
        int newSquare = upgradeStorage.GetTowers(0), newTriangle = upgradeStorage.GetTowers(1), newCircle = upgradeStorage.GetTowers(2), newHexagon = upgradeStorage.GetTowers(3);
        float currentValue = 0, afterValue = 0;

        if (shownStats.squares)
        {
            currentValue = oldSquare;
            afterValue = newSquare;
            changesDescription.text += "Square Towers: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.triangles)
        {
            currentValue = oldTriangle;
            afterValue = newTriangle;
            changesDescription.text += "Triangle Towers: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.circles)
        {
            currentValue = oldCircle;
            afterValue = newCircle;
            changesDescription.text += "Circle Towers: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.hexagons)
        {
            currentValue = oldHexagon;
            afterValue = newHexagon;
            changesDescription.text += "Hexagon Towers: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.baseHealth)
        {
            currentValue = beforeHp;
            afterValue = afterHp;
            changesDescription.text += "Base Health: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }


        if (shownStats.attackDamageShow)
        {
            currentValue = oldTower.GetComponent<Tower>().attackDamage;
            afterValue = afterTower.GetComponent<Tower>().attackDamage;
            changesDescription.text += "Bullet Damamge: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.rangeShow)
        {
            currentValue = oldTower.GetComponent<Tower>().range;
            afterValue = afterTower.GetComponent<Tower>().range;
            changesDescription.text += "Tower Range: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.projectileCountShow)
        {
            currentValue = oldTower.GetComponent<Tower>().projectileCount;
            afterValue = afterTower.GetComponent<Tower>().projectileCount;
            changesDescription.text += "Shot Count: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.attackSpeedShow)
        {
            currentValue = oldTower.GetComponent<Tower>().attackSpeed;
            afterValue = afterTower.GetComponent<Tower>().attackSpeed;
            changesDescription.text += "Attack Speed: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.knockbackShow)
        {
            currentValue = oldTower.GetComponent<Tower>().knockback;
            afterValue = afterTower.GetComponent<Tower>().knockback;
            changesDescription.text += "Knockback: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.bulletSpreadShow)
        {
            currentValue = oldTower.GetComponent<Tower>().bulletSpread;
            afterValue = afterTower.GetComponent<Tower>().bulletSpread;
            changesDescription.text += "Spread Angle: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(true, currentValue, afterValue);
            }
        }
        if (shownStats.bulletPierceShow)
        {
            currentValue = oldTower.GetComponent<Tower>().bulletPierce;
            afterValue = afterTower.GetComponent<Tower>().bulletPierce;
            changesDescription.text += "Bullet Pierce: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            }
            else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }
        if (shownStats.bulletSpeedShow)
        {
            currentValue = oldTower.GetComponent<Tower>().bulletSpeed;
            afterValue = afterTower.GetComponent<Tower>().bulletSpeed;
            changesDescription.text += "Bullet Speed: ";
            if (maxed)
            {
                changesDescription.text += currentValue + "\n";
            } else
            {
                WriteStats(false, currentValue, afterValue);
            }
        }

        Destroy(oldTower);
        Destroy(afterTower);
        Destroy(beforeBase.gameObject);
        Destroy(afterBase.gameObject);
        upgradeStorage.LoadData();

        if (changesDescription.text.Length <= 10)
        {
            changesDescription.text = "";
            descBox.GetComponent<RectTransform>().SetParent(descCanvas);
            descBox.transform.localPosition = Vector3.up * 0.5f;
            changesDescription.enabled = false;
        }
    }
    private void WriteStats(bool inverted, float currentValue, float afterValue)
    {
        if (inverted)
        {
            if (afterValue < currentValue)
            {
                changesDescription.text += currentValue + " -> <color=#4F4>" + afterValue + "</color>\n";
            }
            else if (afterValue > currentValue)
            {
                changesDescription.text += currentValue + " -> <color=#F44>" + afterValue + "</color>\n";
            }
        }
        else
        {
            if (afterValue < currentValue)
            {
                changesDescription.text += currentValue + " -> <color=#F44>" + afterValue + "</color>\n";
            }
            else if (afterValue > currentValue)
            {
                changesDescription.text += currentValue + " -> <color=#4F4>" + afterValue + "</color>\n";
            }
        }
    }
    private void UnlockSkill(ButtonControl skill)
    {
        GameObject line = new GameObject();
        if (skill.transform.position.x > transform.position.x)
        {
            if (skill.transform.position.y > transform.position.y)
            {
                line = Instantiate(lineDiag, transform);
                line.transform.eulerAngles = Vector3.forward * 0;
            }
            else if (skill.transform.position.y < transform.position.y)
            {
                line = Instantiate(lineDiag, transform);
                line.transform.eulerAngles = Vector3.forward * -90;
            } else
            {
                line = Instantiate(lineFlat, transform);
            }
        } else if (skill.transform.position.x < transform.position.x)
        {
            if (skill.transform.position.y > transform.position.y)
            {
                line = Instantiate(lineDiag, transform);
                line.transform.eulerAngles = Vector3.forward * 90;
            }
            else if (skill.transform.position.y < transform.position.y)
            {
                line = Instantiate(lineDiag, transform);
                line.transform.eulerAngles = Vector3.forward * -180;
            }
            else
            {
                line = Instantiate(lineFlat, transform);
                line.transform.eulerAngles = Vector3.forward * -180;
            }
        } else
        {
            if (skill.transform.position.y < transform.position.y)
            {
                line = Instantiate(lineFlat, transform);
                line.transform.eulerAngles = Vector3.forward * -90;
            }
            else
            {
                line = Instantiate(lineFlat, transform);
                line.transform.eulerAngles = Vector3.forward * 90;
            }
        }
        lines.Add(line);
        skill.gameObject.SetActive(true);
    }
    private void Update()
    {
        foreach (GameObject line in lines)
        {
            line.transform.localScale = Vector3.one / transform.localScale.x;
        }
    }
}
