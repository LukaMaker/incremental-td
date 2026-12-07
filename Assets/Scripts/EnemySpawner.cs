using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private TextWriter title, time, bitsEarned;
    [SerializeField] private Color pathOn, pathOff;
    [SerializeField] private GameObject Enemies, postWaveScreen, overlay, selfDesctructButton;
    [SerializeField] private HealthControl healthControl;
    [SerializeField] private EnemyPositions enemyPositions;
    [SerializeField] private Path[] paths;
    [SerializeField] private WaveLoader waveLoader;
    private int curWave, curDeaths, maxEnemies;
    private int waveBits = 0;
    private string titleText, timeText, bitsText;
    private float timeStarted;
    private bool finished = false;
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

    public void LoadPaths(int waveNumber)
    {
        curWave = waveNumber;
        foreach (Path path in paths)
        {
            path.InitializePath(pathOff, enemyPositions, Enemies);
        }
        foreach (int pathId in waveLoader.GetWaves()[waveNumber].pathIds)
        {
            paths[pathId].InitializePath(pathOn, enemyPositions, Enemies);
        }
        //get total enemy count for this wave
        maxEnemies = 0;
        Wave wave = waveLoader.GetWaves()[waveNumber];
        int interval = 0, maxInterval = wave.spawnInstances.Count;
        while (interval < maxInterval)
        {
            SpawnInstance instance = wave.spawnInstances[interval];

            foreach (PathSpawns pathSpawn in instance.pathSpawns)
            {
                foreach (EnemySpawn enemySpawn in pathSpawn.enemySpawns)
                {
                    maxEnemies++;
                }
            }
            interval++;
        }
    }
    public List<Path> GetActivePaths()
    {
        List<Path> output = new List<Path>();
        foreach (int pathId in waveLoader.GetWaves()[curWave].pathIds)
        {
            output.Add(paths[pathId]);
        }
        return output;
    }
    public void StartWave(int waveNumber)
    {
        timeStarted = Time.time;
        StartCoroutine(SpawnWave(curWave));
    }
    public IEnumerator SpawnWave(int waveNumber)
    {
        Wave wave = waveLoader.GetWaves()[waveNumber];
        int interval = 0, maxInterval = wave.spawnInstances.Count;
        while (interval < maxInterval)
        {
            SpawnInstance instance = wave.spawnInstances[interval];

            foreach (PathSpawns pathSpawn in instance.pathSpawns)
            {
                foreach (EnemySpawn enemySpawn in pathSpawn.enemySpawns)
                {
                    paths[pathSpawn.pathId].SpawnEnemy(enemySpawn.enemy, healthControl, enemySpawn.tier);
                }
            }

            if (interval >= wave.spawnFrequency.Length)
            {
                yield return new WaitForSeconds(wave.spawnFrequency[wave.spawnFrequency.Length-1]);
            } else
            {
                yield return new WaitForSeconds(wave.spawnFrequency[interval]);
            }
            interval++;
        }
    }
    public void AddBits(int amount)
    {
        waveBits += Mathf.RoundToInt(amount);
    }
    public int GetBits()
    {
        return waveBits;
    }
    public void EnemyDeath(Enemy enemy)
    {
        if (finished) { return; }
        waveBits += enemy.GetBits();
        curDeaths++;
        if (curDeaths == maxEnemies)
        {
            //wave done
            PostGameScreen(true);
        }
    }
    public void PostGameScreen(bool win)
    {
        GameSettings.instance.StopCombatMusic();
        int totalBits = 0;
        finished = true;
        selfDesctructButton.SetActive(false);
        postWaveScreen.SetActive(true);
        overlay.SetActive(true);
        if (win)
        {
            titleText = "WAVE " + FindAnyObjectByType<UpgradeStorage>().curWave + " COMPLETED";
            FindAnyObjectByType<UpgradeStorage>().curWave++;
        } else
        {
            titleText = "WAVE " + FindAnyObjectByType<UpgradeStorage>().curWave + " FAILED";
        }
        timeText = Mathf.RoundToInt((Time.time - timeStarted) * 1000).ToString() + "ms duration";
        int timeBits = Mathf.RoundToInt((Time.time - timeStarted) * FindAnyObjectByType<UpgradeStorage>().bitpassive);
        totalBits = waveBits + timeBits;
        bitsText = waveBits + " bits collected\n";
        if (timeBits != 0)
        {
            bitsText += timeBits + " time bonus bits\n";
        }
        float bitMult = 1 + FindAnyObjectByType<UpgradeStorage>().bits20overall * 0.2f;
        totalBits = Mathf.RoundToInt(totalBits * bitMult);
        if (bitMult != 1)
        {
            bitsText += (bitMult - 1)*100 + "% bit multiplier\n";
        }
        bitsText += "----------------------\n" + totalBits + " total bits";
        waveBits = totalBits;

        //disable all lights
        healthControl.GetComponent<Image>().enabled = false;
        FindAnyObjectByType<TowerControl>().TurnOffLights();
        StartCoroutine(DrawCredits());
    }
    private IEnumerator DrawCredits()
    {
        title.gameObject.SetActive(true);
        yield return title.GetComponent<TextWriter>().Write(titleText);
        time.gameObject.SetActive(true);
        yield return time.GetComponent<TextWriter>().Write(timeText);
        bitsEarned.gameObject.SetActive(true);
        yield return bitsEarned.GetComponent<TextWriter>().Write(bitsText);
    }
}
