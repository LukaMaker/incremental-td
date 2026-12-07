using UnityEngine;
using UnityEngine.UI;

public class SwapTree : ButtonEvent
{
    private bool on = true;
    [SerializeField] private SkillNavigation skillNavigation;
    [SerializeField] private Transform thisTree;
    [SerializeField] private Transform[] otherTrees;
    private void Start()
    {
        on = true;
        transform.GetChild(1).GetComponent<Image>().color = new Vector4(0.8f, 1, 0.8f, 1);
    }
    public override void Click()
    {
        on = true;
        transform.GetChild(1).GetComponent<Image>().color = new Vector4(0.8f, 1, 0.8f, 1);

        thisTree.gameObject.SetActive(true);
        skillNavigation.ChangeTree(thisTree);
        foreach (Transform t in otherTrees)
        {
            t.gameObject.SetActive(false);
        }
    }

    public override void ResetButton()
    {
        return;
    }
    private void Update()
    {
        if (on)
        {
            if (!thisTree.gameObject.activeSelf)
            {
                on = false;
                transform.GetChild(1).GetComponent<Image>().color = new Vector4(1, 1, 1, 1);
            }
        }
    }
}
