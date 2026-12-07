using TMPro;
using UnityEngine;

public class SkillNavigation : MonoBehaviour
{
    private Transform cursor, currentSection;
    [SerializeField] private Transform holder, general;
    [SerializeField] private TextMeshProUGUI gameplayButton;
    void Start()
    {
        cursor = FindAnyObjectByType<MouseControl>().transform;
        currentSection = general;
        gameplayButton.text = "WAVE " + FindAnyObjectByType<UpgradeStorage>().curWave;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (!cursor.GetComponent<MouseControl>().hovering)
            {
                currentSection.SetParent(cursor);
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            currentSection.SetParent(holder);
        }
    }
    public void ChangeTree(Transform tree)
    {
        currentSection.SetParent(holder);
        currentSection = tree;
    }
}
