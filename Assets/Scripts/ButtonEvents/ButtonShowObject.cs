using System.Collections.Generic;
using UnityEngine;

public class ButtonShowObject : ButtonEvent
{
    public List<GameObject> showObjects;
    public override void Click()
    {
        foreach (GameObject showObject in showObjects)
        {
            showObject.SetActive(true);
        }
    }

    public override void ResetButton()
    {
        return;
    }
}
