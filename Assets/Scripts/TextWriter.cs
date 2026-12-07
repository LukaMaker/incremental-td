using System.Collections;
using System.Linq.Expressions;
using TMPro;
using UnityEngine;

public class TextWriter : MonoBehaviour
{
    public bool doneWriting;
    public TextWriter next;
    private bool writing = false;
    private TextMeshProUGUI tmPro;
    private AudioSource sfx;
    private string defaultText;
    public float typeSpeed = 20;
    private void Awake()
    {
        Initialize();
    }
    public int GetLetters()
    {
        return defaultText.Length;
    }
    public void Initialize()
    {
        tmPro = GetComponent<TextMeshProUGUI>();
        defaultText = tmPro.text;
    }
    public void Blank()
    {
        tmPro.text = "";
    }
    public void ResetText()
    {
        if (sfx != null)
        {
            Destroy(sfx.gameObject);
        }
        tmPro = GetComponent<TextMeshProUGUI>();
        tmPro.text = defaultText;
        StopAllCoroutines();
        writing = false;
    }
    public IEnumerator Write(string text)
    {
        if (doneWriting)
        {
            if (text == "")
            {
                text = defaultText;
            }
            
            tmPro = GetComponent<TextMeshProUGUI>();
            tmPro.text = text + "_";
            if (next != null && next.gameObject.activeInHierarchy)
            {
                StartCoroutine(next.Write(""));
            }
        }
        else
        {

            if (!writing)
            {
                writing = true;
                if (text == "")
                {
                    text = defaultText;
                }
                if (sfx != null)
                {
                    Destroy(sfx.gameObject);
                }
                sfx = GameSettings.instance.PlaySound(GameSettings.instance.typingSound, 0);
                sfx.loop = true;
                float speed;
                string curText = "";
                string end = "_";
                tmPro = GetComponent<TextMeshProUGUI>();
                tmPro.text = curText + end;
                for (int i = 0; i < text.Length; i++)
                {
                    speed = Random.Range(0.7f, 1.3f);
                    curText += text[i];
                    tmPro.text = curText + end;
                    sfx.pitch = speed * typeSpeed / 25;
                    yield return new WaitForSeconds(1 / (speed * typeSpeed));
                    if (!writing)
                    {
                        break;
                    }
                }
                if (sfx != null)
                {
                    Destroy(sfx.gameObject);
                }
                writing = false;
            }
            if (next != null && next.gameObject.activeInHierarchy)
            {
                StartCoroutine(next.Write(""));
            }
        }
        yield return 0;
    }
    private void OnDestroy()
    {
        ResetText();
    }
}
