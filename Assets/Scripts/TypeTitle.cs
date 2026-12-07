using System.Collections;
using UnityEngine;

public class TypeTitle : MonoBehaviour
{
    /// <summary>
    ///  Types the title on Scene Load
    /// </summary>
    [SerializeField] private TextWriter[] textWriters;
    void Start()
    {
        StartCoroutine(WriteInitialText());
    }
    private IEnumerator WriteInitialText()
    {
        foreach (TextWriter writer in  textWriters)
        {
            yield return writer.Write("");
        }
        yield return 0;
    }
}
