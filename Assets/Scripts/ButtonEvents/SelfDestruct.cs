using UnityEngine;

public class SelfDestruct : ButtonEvent
{
    public override void Click()
    {
        FindAnyObjectByType<HealthControl>().Lose();
    }

    public override void ResetButton()
    {
        return;
    }
}
