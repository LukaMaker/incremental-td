using UnityEngine;

public class FloaterSpawner : MonoBehaviour
{
    [SerializeField] private GameObject floater;
    void Start()
    {
        AddFloaters(100);
    }  
    public void AddFloaters(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            Instantiate(floater, transform);
        }
    }
    public void RemoveFloaters(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (transform.childCount > 0)
            {
                Destroy(transform.GetChild(transform.childCount - 1).gameObject);
            } else {
                break;
            }
        }
    }
}
