using TMPro;
using UnityEngine;

public class SkillTree : MonoBehaviour
{
    private UpgradeStorage upgradeStorage;
    [SerializeField] private TextMeshProUGUI bitCount;
    [SerializeField] private GameObject squareUp, triangleUp, circleUp, hexagonUp;
    [SerializeField] private GameObject treeHolder;
    void Start()
    {
        upgradeStorage = FindAnyObjectByType<UpgradeStorage>();
        upgradeStorage.SetSkillTree(this);
        bitCount.text = "<color=#F44>bits: " + upgradeStorage.bits + "</color>";
        bitCount.transform.GetComponent<TextWriter>().Initialize();

        squareUp.SetActive(false);
        triangleUp.SetActive(false);
        circleUp.SetActive(false);
        hexagonUp.SetActive(false);
    }
    public void UpdateBitText()
    {
        bitCount.text = "<color=#F44>bits: " + upgradeStorage.bits + "</color>";
        bitCount.transform.GetComponent<TextWriter>().Initialize();
        StartCoroutine(bitCount.transform.GetComponent<TextWriter>().Write(""));
    }
    public void RefreshSkills(ButtonControl clicked)
    {
        GameObject current = new GameObject();
        for (int i = 0; i < treeHolder.transform.childCount; i++)
        {
            if (treeHolder.transform.GetChild(i).gameObject.activeSelf)
            {
                current = treeHolder.transform.GetChild(i).gameObject;
            }
            treeHolder.transform.GetChild(i).gameObject.SetActive(true);
        }
        foreach (Upgrade up in treeHolder.GetComponentsInChildren<Upgrade>())
        {
            up.UpdateSkill();
        }
        for (int i = 0; i < treeHolder.transform.childCount; i++)
        {
            treeHolder.transform.GetChild(i).gameObject.SetActive(false);
        }
        current.SetActive(true);
        clicked.MouseHovering();
    }
    void Update()
    {
        if (!squareUp.activeSelf)
        {
            if (upgradeStorage.GetTowers(0) != 0)
            {
                squareUp.SetActive(true);
            }
        }
        if (!triangleUp.activeSelf)
        {
            if (upgradeStorage.GetTowers(1) != 0)
            {
                triangleUp.SetActive(true);
            }
        }
        if (!circleUp.activeSelf)
        {
            if (upgradeStorage.GetTowers(2) != 0)
            {
                circleUp.SetActive(true);
            }
        }
        if (!hexagonUp.activeSelf)
        {
            if (upgradeStorage.GetTowers(3) != 0)
            {
                hexagonUp.SetActive(true);
            }
        }
    }
}
