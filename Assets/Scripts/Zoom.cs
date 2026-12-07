using UnityEngine;

public class Zoom : MonoBehaviour
{
    public Transform tree, mouse, holder;
    public float min, max;
    void Start()
    {
        mouse = FindAnyObjectByType<MouseControl>().transform;
    }

    void Update()
    {
        if (Input.mouseScrollDelta.y > 0)
        {
            if (tree.localScale.x < max)
            {
                tree.SetParent(mouse);
                tree.localScale *= 2;
                tree.SetParent(holder);
            }
        } else if (Input.mouseScrollDelta.y < 0)
        {
            if (tree.localScale.x > min)
            {
                tree.SetParent(mouse);
                tree.localScale *= 0.5f;
                tree.SetParent(holder);
            }
        }
    }
}
