using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Wave
{
    public List<int> pathIds;
    public float[] spawnFrequency; //loops the last one
    public List<SpawnInstance> spawnInstances;
}

[Serializable]
public class SpawnInstance
{
    public List<PathSpawns> pathSpawns;
}

[Serializable]
public class PathSpawns
{
    public int pathId;
    public List<EnemySpawn> enemySpawns; //int of the tuple is tier
}

[Serializable]
public class EnemySpawn
{
    public GameObject enemy;
    public int tier;
}