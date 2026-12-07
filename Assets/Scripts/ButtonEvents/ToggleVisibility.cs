using UnityEngine;

public class ToggleVisibility : ButtonEvent
{
    [SerializeField] private GameObject[] stuff;
    public override void Click()
    {
        foreach (GameObject go in stuff)
        {
            go.SetActive(!go.activeSelf);
        }
    }

    public override void ResetButton()
    {
        return;
    }
}
