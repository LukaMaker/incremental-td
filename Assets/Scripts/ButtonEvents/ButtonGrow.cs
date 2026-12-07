using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public class ButtonGrow : ButtonEvent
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
        StartCoroutine(InitialHoverGrow());
        if (audioSource != null)
        {
            Destroy(audioSource.gameObject);
        }
        audioSource = GameSettings.instance.PlaySound(GameSettings.instance.hoverSound, 0.025f);
    }
    private IEnumerator InitialHoverGrow()
    {
        float size = GameSettings.instance.buttonHoverSize;
        rectTransform.localScale = originalScale;
        for (int i = 0; i < 41; i++)
        {
            rectTransform.localScale += originalScale * (30 - i) * size / 400;
            yield return new WaitForSeconds(1 / 120);
        }
        rectTransform.localScale = originalScale * (1 + size);
    }

    public override void ResetButton()
    {
        StopAllCoroutines();
    }
}
