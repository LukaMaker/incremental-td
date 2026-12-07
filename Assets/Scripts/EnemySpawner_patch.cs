// EnemySpawner_patch.cs
// THIS IS NOT A FULL FILE — it shows only the changes needed to EnemySpawner.cs
// to use WaveLoader instead of the serialized waves[] array.
//
// CHANGES SUMMARY:
//   1. Remove: [SerializeField] private Wave[] waves;
//   2. Add:    [SerializeField] private WaveLoader waveLoader;
//   3. Replace all: waves[waveNumber]  with  waveLoader.GetWaves()[waveNumber]
//   4. Update Start() to validate wave count
//
// Minimal diff shown below:

/*
// --- REMOVE THIS ---
[SerializeField] private Wave[] waves;

// --- ADD THIS (same GameObject as EnemySpawner, or drag reference in Inspector) ---
[SerializeField] private WaveLoader waveLoader;

// --- UPDATE Start() ---
void Start()
{
    int targetWave = FindAnyObjectByType<UpgradeStorage>().curWave;

    Wave[] waves = waveLoader.GetWaves();
    if (waves == null || waves.Length == 0)
    {
        Debug.LogError("[EnemySpawner] No wave data loaded. Check waves.csv in StreamingAssets.");
        return;
    }
    if (targetWave >= waves.Length)
    {
        Debug.LogError($"[EnemySpawner] curWave ({targetWave}) exceeds loaded wave count ({waves.Length}).");
        return;
    }

    LoadPaths(targetWave);
}

// --- UPDATE LoadPaths() and all other waves[] references ---
// Replace:  Wave wave = waves[waveNumber];
// With:     Wave wave = waveLoader.GetWaves()[waveNumber];
//
// That's the only change needed in LoadPaths(), StartWave(), SpawnWave(), etc.
// GetWaves() is cached after first call so repeated access is free.
*/

// --- SETUP STEPS IN UNITY ---
// 1. Add WaveLoader component to the same GameObject as EnemySpawner
//    (or any GameObject — then drag it into the waveLoader field)
// 2. In the WaveLoader Inspector, set:
//    - CSV File Name: waves.csv
//    - Enemy Library: add 3 entries:
//        key: "circle"   prefab: [your circle enemy prefab]
//        key: "triangle" prefab: [your triangle enemy prefab]
//        key: "square"   prefab: [your square enemy prefab]
// 3. Create Assets/StreamingAssets/ folder if it doesn't exist
// 4. Copy waves.csv into Assets/StreamingAssets/waves.csv
// 5. Remove the old [SerializeField] Wave[] waves field from EnemySpawner
//    (or keep it but stop using it — your call, though removing is cleaner)
