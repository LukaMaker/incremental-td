using System.Collections.Generic;
using UnityEngine;

public class Path : MonoBehaviour
{
    private EnemyPositions enemyPositions;
    private GameObject enemyHolder;
    private List<float> pointDistances;
    private List<Vector3> points;
    private Color pathColour;
    [SerializeField] private bool background;
    [SerializeField] private Color backColour;
    private void Start()
    {
        if (background)
        {
            pathColour = backColour;
            InitializePathColour();
        }
    }
    public void InitializePath(Color colour, EnemyPositions enemyPositions, GameObject enemyHolder)
    {
        pathColour = colour;
        this.enemyPositions = enemyPositions;
        this.enemyHolder = enemyHolder;
        InitializePathColour();
    }
    public List<(int, int)> GetCoordinateList() // coordinates are broken up into quarter units
    {
        List<(int, int)> coordinates = new List<(int, int)> ();
        for (int i = 0; i < points.Count-1; i++)
        {
            Vector3 curVector = points[i];
            coordinates.Add((Mathf.RoundToInt(curVector.x * 4), Mathf.RoundToInt(curVector.y * 4)));
            while (curVector != points[i+1])
            {
                curVector += 0.25f * (points[i + 1] - curVector) / (points[i + 1] - curVector).magnitude;
                coordinates.Add((Mathf.RoundToInt(curVector.x * 4), Mathf.RoundToInt(curVector.y * 4)));
            }
        }
        return coordinates;
    }
    public void SpawnEnemy(GameObject enemy, HealthControl healthControl, int tier)
    {
        Instantiate(enemy, enemyHolder.transform).GetComponent<Enemy>().SetPath(this, healthControl, enemyPositions, tier).StartPathing();
    }
    public void InitializePathColour()
    {
        foreach (SpriteRenderer sprite in  transform.GetComponentsInChildren<SpriteRenderer>())
        { 
            sprite.color = pathColour; 
        }
    }
    public void InitializePoints()
    {
        pointDistances = new List<float>();
        pointDistances.Add(0.0f);
        points = new List<Vector3>();
        for (int i = transform.childCount-1; i > -1 ; i--)
        {
            points.Add(transform.GetChild(i).position);
            if (i !=  transform.childCount-1)
            {
                pointDistances.Add(pointDistances[pointDistances.Count - 1] + (points[points.Count - 1] - points[points.Count - 2]).magnitude);
            }
        }
    }

    public Vector3 GetNextPoint(float distance)
    {
        for (int i = pointDistances.Count - 1; i > -1; i--)
        {
            if (pointDistances[i] < distance)
            {
                return points[i];
            }
        }
        return points[0];
    }
    public Vector3 GetLastPoint(float distance)
    {
        for (int i = 0; i < pointDistances.Count; i++)
        {
            if (pointDistances[i] > distance)
            {
                return points[i];
            }
        }
        return points[points.Count - 1];
    }

    public float MaxDistance()
    {
        return pointDistances[pointDistances.Count - 1];
    }

    public Vector3 GetStartPosition()
    {
        return points[points.Count - 1];
    }
}
