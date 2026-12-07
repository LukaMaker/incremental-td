using System.Collections;
using TMPro;
using UnityEngine;

public class Resize : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI description;
    [SerializeField] private RectTransform back, botEdge, topEdge, desc;
    private bool resized = false;
    public void resize()
    {
        if (resized) return;
        if (description != null && description.gameObject.activeInHierarchy)
        {
            resized = true;
            int letters = description.transform.GetComponent<TextWriter>().GetLetters();
            int mult = Mathf.FloorToInt(letters / 75f) + 1;
            
            back.localScale = new Vector3(back.localScale.x, back.localScale.y * mult, 1);
            botEdge.localScale = new Vector3(botEdge.localScale.x, botEdge.localScale.y / mult, 1);
            topEdge.localScale = new Vector3(topEdge.localScale.x, topEdge.localScale.y / mult, 1);
            desc.localScale = new Vector3(desc.localScale.x, desc.localScale.y / mult, 1);
        }
    }
    private void Start()
    {
        StartCoroutine(WaitToResize());
    }
    private IEnumerator WaitToResize()
    {
        yield return new WaitUntil(() => (description != null && description.gameObject.activeInHierarchy));
        resize();
    }
}
