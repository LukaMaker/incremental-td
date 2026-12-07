using UnityEngine;

public class ButtonShowDescription : ButtonEvent
{
    public GameObject descriptionObject;
    public TextWriter descriptionText, next1, next2;

    public override void Click()
    {
        descriptionObject.SetActive(true);
        if (descriptionText != null)
        {
            if (descriptionText.GetComponent<Resize>() != null)
            {
                descriptionText.GetComponent<Resize>().resize();
            }
            if (next1 != null)
            {
                next1.Blank();
                descriptionText.next = next1;
            }
            if (next2 != null)
            {
                next2.Blank();
                next1.next = next2;
            }
            StartCoroutine(descriptionText.Write(""));
        }
    }

    public override void ResetButton()
    {
        descriptionObject.SetActive(false);
        descriptionText.ResetText();
        if (next1 != null)
        {
            next1.ResetText();
        }
        if (next2 != null)
        {
            next2.ResetText();
        }
    }
}
