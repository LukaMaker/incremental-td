using System.Collections.Generic;
using UnityEngine;

public class ButtonHideObject : ButtonEvent
{
    public List<GameObject> hideObjects;
    public override void Click()
    {
        foreach (GameObject hideObject in hideObjects)
        {
            hideObject.SetActive(false);
        }
    }

    public override void ResetButton()
    {
        return;
    }
}
