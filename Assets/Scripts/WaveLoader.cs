using System;
using System.Collections.Generic;
using IOPath = System.IO.Path;
using UnityEngine;

/// <summary>
/// Loads wave data from a CSV file in StreamingAssets.
/// Drop this on the same GameObject as EnemySpawner and call GetWaves() instead of
/// using the serialized waves[] array directly.
///
/// CSV format (one row per enemy group):
///   wave, paths, enemy_type, tier, count, spawn_delay, group_delay
///
///   wave        : int, 0-indexed wave number
///   paths       : semicolon-separated path IDs, e.g. "0" or "0;2;5"
///   enemy_type  : string matching a key in the enemy prefab dictionary (see EnemyLibrary)
///   tier        : int 0-9, maps to Enemy.SetTier()
///   count       : int, how many of this enemy in this group
///   spawn_delay : float, seconds between individual spawns within this group
///   group_delay : float, seconds after wave start before this group begins spawning
///
/// Example rows:
///   0,0,circle,2,5,0.8,0
///   0,0;2,triangle,1,3,1.2,2.0
///   1,0;1,circle,3,8,0.6,0
///   1,0;1,square,2,2,2.0,4.0
/// </summary>
public class WaveLoader : MonoBehaviour
{
    [SerializeField] private string csvFileName = "waves.csv"; // relative to StreamingAssets/

    // Map enemy_type strings to prefabs. Populate in Inspector.
    [SerializeField] private EnemyEntry[] enemyLibrary;

    [Serializable]
    public class EnemyEntry
    {
        public string key;          // matches CSV enemy_type column, e.g. "circle"
        public GameObject prefab;
    }

    private Dictionary<string, GameObject> enemyDict;
    private Wave[] cachedWaves;

    private void Awake()
    {
        enemyDict = new Dictionary<string, GameObject>(StringComparer.OrdinalIgnoreCase);
        foreach (var entry in enemyLibrary)
        {
            if (entry.prefab != null)
                enemyDict[entry.key] = entry.prefab;
        }
    }

    /// <summary>
    /// Returns the full wave array parsed from the CSV.
    /// Result is cached after first call.
    /// </summary>
    public Wave[] GetWaves()
    {
        if (cachedWaves != null) return cachedWaves;
        cachedWaves = ParseCSV(GetCSVPath());
        return cachedWaves;
    }

    /// <summary>
    /// Force a reload from disk — useful during development if you edit the CSV at runtime.
    /// </summary>
    public void ReloadCSV()
    {
        cachedWaves = null;
        GetWaves();
    }

    // -------------------------------------------------------------------------
    // Parsing
    // -------------------------------------------------------------------------

    private string GetCSVPath()
    {
        return IOPath.Combine(Application.streamingAssetsPath, csvFileName);
    }

    private Wave[] ParseCSV(string path)
    {
        if (!System.IO.File.Exists(path))
        {
            Debug.LogError($"[WaveLoader] CSV not found at: {path}");
            return Array.Empty<Wave>();
        }

        // Raw rows keyed by wave index.
        // Each wave accumulates a list of GroupRows.
        var waveRows = new Dictionary<int, List<GroupRow>>();

        string[] lines = System.IO.File.ReadAllLines(path);
        for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            string line = lines[lineIndex].Trim();

            // Skip blank lines and comment lines (starting with #)
            if (string.IsNullOrEmpty(line) || line.StartsWith("#")) continue;

            // Skip header row if present
            if (lineIndex == 0 && line.StartsWith("wave", StringComparison.OrdinalIgnoreCase)) continue;

            GroupRow row;
            if (!TryParseRow(line, lineIndex + 1, out row)) continue;

            if (!waveRows.ContainsKey(row.waveIndex))
                waveRows[row.waveIndex] = new List<GroupRow>();

            waveRows[row.waveIndex].Add(row);
        }

        if (waveRows.Count == 0)
        {
            Debug.LogWarning("[WaveLoader] CSV parsed but no valid rows found.");
            return Array.Empty<Wave>();
        }

        // Find the highest wave index to size the output array.
        int maxWave = 0;
        foreach (int key in waveRows.Keys)
            if (key > maxWave) maxWave = key;

        Wave[] waves = new Wave[maxWave + 1];

        for (int w = 0; w <= maxWave; w++)
        {
            waves[w] = new Wave();
            waves[w].pathIds = new List<int>();
            waves[w].spawnInstances = new List<SpawnInstance>();

            if (!waveRows.ContainsKey(w))
            {
                Debug.LogWarning($"[WaveLoader] Wave {w} has no rows in CSV — it will be empty.");
                continue;
            }

            List<GroupRow> rows = waveRows[w];

            // Collect unique path IDs for this wave.
            var pathIdSet = new HashSet<int>();
            foreach (var row in rows)
                foreach (int pid in row.pathIds)
                    pathIdSet.Add(pid);
            waves[w].pathIds = new List<int>(pathIdSet);

            // Build SpawnInstances.
            // Each GroupRow becomes its own SpawnInstance (group_delay controls timing).
            // Within a group, each enemy in count gets its own EnemySpawn,
            // and spawn_delay is exposed via spawnFrequency.
            waves[w].spawnInstances = BuildSpawnInstances(rows);

            // spawnFrequency: one entry per SpawnInstance (the delay *after* that instance).
            // We use spawn_delay of the row as the per-enemy delay.
            // group_delay is handled by inserting empty SpawnInstances as time padding.
            waves[w].spawnFrequency = BuildSpawnFrequency(rows);
        }

        Debug.Log($"[WaveLoader] Loaded {waves.Length} waves from {path}");
        return waves;
    }

    private List<SpawnInstance> BuildSpawnInstances(List<GroupRow> rows)
    {
        // Sort by group_delay so waves spawn in the right order.
        rows.Sort((a, b) => a.groupDelay.CompareTo(b.groupDelay));

        var instances = new List<SpawnInstance>();
        float lastDelay = 0f;

        foreach (var row in rows)
        {
            // If there's a gap between the last group and this one,
            // insert empty SpawnInstances to represent the wait time.
            // Each empty instance + a spawnFrequency entry of (gap/steps) works,
            // but simplest is: one empty instance per 0.5s of gap (matches EnemySpawner cadence).
            float gap = row.groupDelay - lastDelay;
            int emptyCount = Mathf.Max(0, Mathf.RoundToInt(gap / 0.5f));
            for (int e = 0; e < emptyCount; e++)
            {
                instances.Add(new SpawnInstance { pathSpawns = new List<PathSpawns>() });
            }

            // Now add one SpawnInstance per enemy in this group,
            // each on its assigned paths.
            for (int i = 0; i < row.count; i++)
            {
                var instance = new SpawnInstance();
                instance.pathSpawns = new List<PathSpawns>();

                foreach (int pathId in row.pathIds)
                {
                    if (!enemyDict.ContainsKey(row.enemyType))
                    {
                        Debug.LogError($"[WaveLoader] Unknown enemy type '{row.enemyType}'. Add it to the EnemyLibrary.");
                        continue;
                    }

                    var pathSpawn = new PathSpawns
                    {
                        pathId = pathId,
                        enemySpawns = new List<EnemySpawn>
                        {
                            new EnemySpawn
                            {
                                enemy = enemyDict[row.enemyType],
                                tier = row.tier
                            }
                        }
                    };
                    instance.pathSpawns.Add(pathSpawn);
                }

                instances.Add(instance);
            }

            lastDelay = row.groupDelay + row.count * row.spawnDelay;
        }

        return instances;
    }

    private float[] BuildSpawnFrequency(List<GroupRow> rows)
    {
        // One frequency entry per SpawnInstance (EnemySpawner loops the last value).
        // For simplicity: every instance within a group uses that group's spawn_delay.
        rows.Sort((a, b) => a.groupDelay.CompareTo(b.groupDelay));

        var freqs = new List<float>();
        float lastDelay = 0f;

        foreach (var row in rows)
        {
            float gap = row.groupDelay - lastDelay;
            int emptyCount = Mathf.Max(0, Mathf.RoundToInt(gap / 0.5f));
            for (int e = 0; e < emptyCount; e++)
                freqs.Add(0.5f);

            for (int i = 0; i < row.count; i++)
                freqs.Add(row.spawnDelay);

            lastDelay = row.groupDelay + row.count * row.spawnDelay;
        }

        return freqs.ToArray();
    }

    // -------------------------------------------------------------------------
    // Row parsing
    // -------------------------------------------------------------------------

    private struct GroupRow
    {
        public int waveIndex;
        public List<int> pathIds;
        public string enemyType;
        public int tier;
        public int count;
        public float spawnDelay;
        public float groupDelay;
    }

    private bool TryParseRow(string line, int lineNumber, out GroupRow row)
    {
        row = default;
        string[] cols = line.Split(',');

        if (cols.Length < 7)
        {
            Debug.LogWarning($"[WaveLoader] Line {lineNumber} has fewer than 7 columns, skipping: '{line}'");
            return false;
        }

        try
        {
            row.waveIndex  = int.Parse(cols[0].Trim());
            row.pathIds    = ParsePathIds(cols[1].Trim());
            row.enemyType  = cols[2].Trim().ToLower();
            row.tier       = int.Parse(cols[3].Trim());
            row.count      = int.Parse(cols[4].Trim());
            row.spawnDelay = float.Parse(cols[5].Trim());
            row.groupDelay = float.Parse(cols[6].Trim());
        }
        catch (Exception ex)
        {
            Debug.LogWarning($"[WaveLoader] Parse error on line {lineNumber}: {ex.Message} — skipping: '{line}'");
            return false;
        }

        if (row.tier < 0 || row.tier > 9)
        {
            Debug.LogWarning($"[WaveLoader] Line {lineNumber}: tier {row.tier} out of range (0-9), clamping.");
            row.tier = Mathf.Clamp(row.tier, 0, 9);
        }

        if (row.count <= 0)
        {
            Debug.LogWarning($"[WaveLoader] Line {lineNumber}: count must be > 0, skipping.");
            return false;
        }

        return true;
    }

    private List<int> ParsePathIds(string raw)
    {
        var ids = new List<int>();
        // Strip surrounding quotes if present (e.g. "0;2;5" in some CSV editors)
        raw = raw.Trim('"');
        foreach (string part in raw.Split(';'))
        {
            if (int.TryParse(part.Trim(), out int id))
                ids.Add(id);
        }
        return ids;
    }
}
