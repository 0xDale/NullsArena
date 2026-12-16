using System;
using System.Collections;
using UnityEngine;

// Волны врагов. Каждая следующая — больше бойцов, они крепче и злее.
// Последняя волна — босс. Победили всех — победа.
public class WaveManager : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefabs; // разные скины бойцов
    [SerializeField] private GameObject bossPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int totalWaves = 5;
    [SerializeField] private float pauseBetweenWaves = 4f;
    [SerializeField] private AudioClip waveSound;

    public int CurrentWave { get; private set; }
    public int TotalWaves => totalWaves;
    public int EnemiesLeft { get; private set; }
    private bool spawning; // пока враги появляются, волну нельзя засчитать пройденной

    public event Action OnWaveStarted;   // GameManager сохраняет игру
    public event Action OnAllWavesCleared;
    public event Action OnEnemiesChanged;

    // Запуск с нужной волны (1 — новая игра, больше — продолжение).
    public void StartFrom(int wave)
    {
        CurrentWave = wave - 1;
        StartCoroutine(NextWave());
    }

    private IEnumerator NextWave()
    {
        CurrentWave++;
        GameMessage.Show(CurrentWave == totalWaves ? "FINAL WAVE: THE BOSS!" : "Wave " + CurrentWave);
        if (waveSound != null) { SoundFX.Play(waveSound, Camera.main.transform.position); }
        OnWaveStarted?.Invoke();

        spawning = true;
        yield return new WaitForSeconds(2f);

        // Сколько врагов и насколько они сильные — зависит от номера волны.
        int count = 1 + CurrentWave;
        int hp = 30 + CurrentWave * 15;
        int damage = 5 + CurrentWave * 2;
        float speed = 3.2f + CurrentWave * 0.2f;

        if (CurrentWave == totalWaves)
        {
            Spawn(bossPrefab, 300, 15, 3.5f);
            count = 2;
        }

        for (int i = 0; i < count; i++)
        {
            GameObject prefab = enemyPrefabs[UnityEngine.Random.Range(0, enemyPrefabs.Length)];
            Spawn(prefab, hp, damage, speed);
            yield return new WaitForSeconds(0.7f); // появляются по очереди
        }

        spawning = false;
        if (EnemiesLeft == 0) { WaveCleared(); } // всех побили ещё до конца спавна
    }

    private void Spawn(GameObject prefab, int hp, int damage, float speed)
    {
        Transform point = spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Length)];
        GameObject enemy = Instantiate(prefab, point.position, point.rotation);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        ai.Setup(hp, damage, speed);
        ai.OnKnockedOut += OnEnemyKnockedOut; // подписка: узнаем, когда враг упал

        EnemiesLeft++;
        OnEnemiesChanged?.Invoke();
    }

    private void OnEnemyKnockedOut()
    {
        EnemiesLeft--;
        OnEnemiesChanged?.Invoke();

        if (EnemiesLeft > 0 || spawning) { return; }
        WaveCleared();
    }

    private void WaveCleared()
    {
        if (CurrentWave >= totalWaves)
        {
            OnAllWavesCleared?.Invoke();
        }
        else
        {
            GameMessage.Show("Wave cleared!");
            StartCoroutine(WaitAndNextWave());
        }
    }

    private IEnumerator WaitAndNextWave()
    {
        yield return new WaitForSeconds(pauseBetweenWaves);
        StartCoroutine(NextWave());
    }
}
