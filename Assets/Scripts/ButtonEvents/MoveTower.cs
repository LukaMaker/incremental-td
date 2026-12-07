using UnityEngine;

public class MoveTower : ButtonEvent
{
    public PlacementMode placementMode;
    public override void Click()
    {
        placementMode.SetPlaced(false);
    }

    public override void ResetButton()
    {
        return;
    }
}
