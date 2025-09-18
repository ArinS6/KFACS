// WaveController.cs
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveController : MonoBehaviour
{
    [Header("Required Components")]
    [SerializeField] private LevelData[] levelDatas;
    [SerializeField] private float LevelStartTimer = 5f;
    [SerializeField] private float SpawnFrequency = 0.1f;

    private EnemyStateController[] stateControllers;
    private PathHolder pathHolder;
    private Coroutine DeployRoutine;

    // Internal: controllers grouped by [level][wave]
    private List<EnemyStateController>[][] waveControllersByLevel;
    // Flat list for easy iteration when needed
    private List<EnemyStateController> allControllers = new List<EnemyStateController>();

    void Start()
    {
        pathHolder = FindAnyObjectByType<PathHolder>();

        PreSpawnEnemies();
        StartWaveTimer();
    }

    private IEnumerator DeployWaveCoroutine()
    {
        // Wait for LevelStartTimer before deploying
        yield return new WaitForSeconds(LevelStartTimer);

        // Select the first wave
        if (waveControllersByLevel == null || waveControllersByLevel.Length == 0) yield break;
        if (waveControllersByLevel[0] == null || waveControllersByLevel[0].Length == 0) yield break;

        var firstWave = waveControllersByLevel[0][0];
        if (firstWave == null) yield break;

        // access pathholder and ask GetPoint() which will return a vector 3 set it as spawn location.
        // Send stateController.Deploy() to each enemy in the list
        foreach (var stateController in firstWave)
        {
            Vector3 spawnPos = pathHolder.GetPoint(0);
            stateController.transform.position = spawnPos;
            stateController.Deploy();

            if (SpawnFrequency > 0f)
                yield return new WaitForSeconds(SpawnFrequency);
        }
    }

    private void PreSpawnEnemies()
    {
        // Spawn offset (below the map)
        Vector3 preSpawnOffset = new Vector3(0f, -100f, 0f);

        // Create a wave list for each level data in Leveldatas
        waveControllersByLevel = new List<EnemyStateController>[levelDatas.Length][];

        for (int i = 0; i < levelDatas.Length; i++)
        {
            var level = levelDatas[i];
            var waves = level.waves;
            waveControllersByLevel[i] = new List<EnemyStateController>[waves.Length];

            // Spawn all enemies inside each level data and assign them to their respective wave lists.
            for (int w = 0; w < waves.Length; w++)
            {
                var wave = waves[w];
                var waveList = new List<EnemyStateController>(wave.count);

                for (int c = 0; c < wave.count; c++)
                {
                    var go = Instantiate(wave.enemyPrefab);

                    // Place pre-spawned enemy below the map
                    go.transform.position = go.transform.position + preSpawnOffset;

                    // Access EnemyStateController using getcomponent on spawned enemies. Keep a list...
                    var esc = go.GetComponent<EnemyStateController>();
                    waveList.Add(esc);
                    allControllers.Add(esc);
                }

                waveControllersByLevel[i][w] = waveList;
            }
        }

        // Cache a flat array if you prefer array access elsewhere
        stateControllers = allControllers.ToArray();

        MakeEnemiesDormant();
    }

    private void MakeEnemiesDormant()
    {
        // stateController.NotifyPoolReturn() will make the enemies dormant. Send to each enemy created.
        foreach (var sc in allControllers)
        {
            sc.ReturnToPool();
        }
    }

    private void StartWaveTimer()
    {
        // if deploy routine is not null close down the present routine
        if (DeployRoutine != null)
        {
            StopCoroutine(DeployRoutine);
            DeployRoutine = null;
        }

        // Start a new deploycorotuine set it as the deploy routine
        DeployRoutine = StartCoroutine(DeployWaveCoroutine());
    }
}
