using System.Collections;
using UnityEngine;

public class ButtonShrink : ButtonEvent
{
    private Vector3 originalScale;
    private RectTransform rectTransform;
    private AudioSource audioSource;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
    }
    public override void Click()
    {
        StartCoroutine(EndHoverGrow());
    }
    private IEnumerator EndHoverGrow()
    {
        rectTransform = GetComponent<RectTransform>();
        float size = 1;
        if (GameSettings.instance)
        {
            size = GameSettings.instance.buttonHoverSize;
        }
        for (int i = 0; i < 21; i++)
        {
            rectTransform.localScale += originalScale * (-20 + i) * size / 600;
            yield return new WaitForSeconds(1 / 120);
        }
        rectTransform.localScale = originalScale;
    }

    public override void ResetButton()
    {
        StopAllCoroutines();
    }
}
