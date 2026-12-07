// WaveDataExporter.cs
// EDITOR-ONLY — put this in an Editor/ folder (e.g. Assets/Editor/WaveDataExporter.cs)
// Use this ONCE to dump your existing Inspector waves[] into CSV format.
// After migration, delete this file.
//
// HOW TO USE:
//   1. Drop this script in Assets/Editor/
//   2. In Unity menu bar: Tools > Export Wave Data to CSV
//   3. Save the file — open it and verify it looks right
//   4. Copy it to Assets/StreamingAssets/waves.csv
//   5. Delete this script

#if UNITY_EDITOR
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public class WaveDataExporter : EditorWindow
{
    [MenuItem("Tools/Export Wave Data to CSV")]
    public static void Export()
    {
        // Find the EnemySpawner in the current scene.
        EnemySpawner spawner = Object.FindFirstObjectByType<EnemySpawner>();
        if (spawner == null)
        {
            EditorUtility.DisplayDialog("Export Failed",
                "No EnemySpawner found in the current scene. Open your gameplay scene first.", "OK");
            return;
        }

        // Access the private waves[] field via SerializedObject.
        SerializedObject so = new SerializedObject(spawner);
        SerializedProperty wavesProp = so.FindProperty("waves");

        if (wavesProp == null || !wavesProp.isArray)
        {
            EditorUtility.DisplayDialog("Export Failed",
                "Could not find 'waves' array on EnemySpawner. Check field name.", "OK");
            return;
        }

        var sb = new StringBuilder();
        sb.AppendLine("# Auto-exported from Unity Inspector");
        sb.AppendLine("# Review and adjust group_delay values — they are estimated from spawnFrequency");
        sb.AppendLine("wave,paths,enemy_type,tier,count,spawn_delay,group_delay");

        for (int w = 0; w < wavesProp.arraySize; w++)
        {
            SerializedProperty wave = wavesProp.GetArrayElementAtIndex(w);
            SerializedProperty pathIds = wave.FindPropertyRelative("pathIds");
            SerializedProperty spawnFreq = wave.FindPropertyRelative("spawnFrequency");
            SerializedProperty spawnInstances = wave.FindPropertyRelative("spawnInstances");

            // Build path ID string (used for the whole wave — we'll refine per-row below)
            var pathList = new System.Collections.Generic.List<string>();
            for (int p = 0; p < pathIds.arraySize; p++)
                pathList.Add(pathIds.GetArrayElementAtIndex(p).intValue.ToString());
            string pathStr = string.Join(";", pathList);

            // Estimate group_delay from spawnFrequency accumulation
            float accumulatedDelay = 0f;
            int freqIndex = 0;

            for (int i = 0; i < spawnInstances.arraySize; i++)
            {
                SerializedProperty instance = spawnInstances.GetArrayElementAtIndex(i);
                SerializedProperty pathSpawnsProp = instance.FindPropertyRelative("pathSpawns");

                if (pathSpawnsProp.arraySize == 0)
                {
                    // Empty instance = timing gap, advance accumulated delay
                    float freq = freqIndex < spawnFreq.arraySize
                        ? spawnFreq.GetArrayElementAtIndex(freqIndex).floatValue
                        : (spawnFreq.arraySize > 0 ? spawnFreq.GetArrayElementAtIndex(spawnFreq.arraySize - 1).floatValue : 1f);
                    accumulatedDelay += freq;
                    freqIndex++;
                    continue;
                }

                float spawnDelay = freqIndex < spawnFreq.arraySize
                    ? spawnFreq.GetArrayElementAtIndex(freqIndex).floatValue
                    : (spawnFreq.arraySize > 0 ? spawnFreq.GetArrayElementAtIndex(spawnFreq.arraySize - 1).floatValue : 1f);

                // Per-pathSpawn row
                for (int ps = 0; ps < pathSpawnsProp.arraySize; ps++)
                {
                    SerializedProperty pathSpawn = pathSpawnsProp.GetArrayElementAtIndex(ps);
                    int pathId = pathSpawn.FindPropertyRelative("pathId").intValue;
                    SerializedProperty enemySpawnsProp = pathSpawn.FindPropertyRelative("enemySpawns");

                    for (int es = 0; es < enemySpawnsProp.arraySize; es++)
                    {
                        SerializedProperty enemySpawn = enemySpawnsProp.GetArrayElementAtIndex(es);
                        SerializedProperty enemyPrefab = enemySpawn.FindPropertyRelative("enemy");
                        int tier = enemySpawn.FindPropertyRelative("tier").intValue;

                        string enemyName = enemyPrefab.objectReferenceValue != null
                            ? enemyPrefab.objectReferenceValue.name.ToLower()
                            : "unknown";

                        // Each instance = 1 enemy, so count = 1 per row here.
                        // The CSV import will reconstruct them as groups — you may want to
                        // manually merge consecutive identical rows after export.
                        sb.AppendLine($"{w},{pathId},{enemyName},{tier},1,{spawnDelay:F2},{accumulatedDelay:F2}");
                    }
                }

                accumulatedDelay += spawnDelay;
                freqIndex++;
            }
        }

        // Ask where to save
        string savePath = EditorUtility.SaveFilePanel(
            "Save Wave CSV",
            Application.dataPath,
            "waves_exported.csv",
            "csv");

        if (!string.IsNullOrEmpty(savePath))
        {
            File.WriteAllText(savePath, sb.ToString());
            Debug.Log($"[WaveExporter] Exported to: {savePath}");
            EditorUtility.DisplayDialog("Export Complete",
                $"Saved to:\n{savePath}\n\nNext steps:\n" +
                "1. Open the CSV and manually merge consecutive identical rows into count > 1\n" +
                "2. Set group_delay for distinct enemy groups within the same wave\n" +
                "3. Copy to Assets/StreamingAssets/waves.csv\n" +
                "4. Wire WaveLoader into EnemySpawner (replace waves[] array)", "OK");
        }
    }
}
#endif
