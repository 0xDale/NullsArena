using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Автоматический тест (лаба 17). Запуск собранной игры с параметром:
//     NullsArena.exe -autotest
// Тест сам открывает арену, вырубает врагов волна за волной и проверяет:
// что волны идут по порядку, что сохранение пишется, что наступает победа.
// Результат пишется в лог игры (Player.log): строки "AUTOTEST ...".
public class AutoTest : MonoBehaviour
{
    private int errors;

    // Этот метод Unity вызывает сам при запуске игры, ещё до первой сцены.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void StartIfRequested()
    {
        foreach (string arg in System.Environment.GetCommandLineArgs())
        {
            if (arg == "-autotest")
            {
                GameObject go = new GameObject("AutoTest");
                DontDestroyOnLoad(go); // переживёт загрузку арены
                go.AddComponent<AutoTest>();
            }
        }
    }

    private IEnumerator Start()
    {
        Log("start");
        SaveSystem.Delete();
        SceneManager.LoadScene("Arena");
        yield return new WaitForSeconds(1f);

        GameManager gm = FindAnyObjectByType<GameManager>();
        WaveManager waves = FindAnyObjectByType<WaveManager>();
        Health player = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        Check(gm != null && waves != null && player != null, "scene objects found");

        player.SetMax(100000, 100000); // чтобы игрока не убили во время теста
        int lastWave = 0;
        float timeout = Time.time + 180f;

        while (gm.State != GameManager.GameState.Victory && Time.time < timeout)
        {
            if (waves.CurrentWave != lastWave)
            {
                Check(waves.CurrentWave == lastWave + 1, "wave order " + lastWave + " -> " + waves.CurrentWave);
                lastWave = waves.CurrentWave;
                yield return null;
                Check(SaveSystem.HasSave && SaveSystem.Load().wave == lastWave, "autosave on wave " + lastWave);
            }

            // Вырубаем всех врагов, которые уже появились.
            foreach (EnemyAI enemy in FindObjectsByType<EnemyAI>())
            {
                if (enemy.CurrentState != EnemyAI.State.Dead)
                {
                    enemy.GetComponent<Health>().TakeDamage(100000, enemy.transform.position);
                }
            }
            yield return new WaitForSeconds(0.5f);
        }

        Check(gm.State == GameManager.GameState.Victory, "victory reached");
        Check(lastWave == waves.TotalWaves, "all " + waves.TotalWaves + " waves played");
        Check(!SaveSystem.HasSave, "save deleted after victory");

        // Проверка загрузки: пишем сохранение вручную и читаем обратно.
        SaveData data = new SaveData();
        data.wave = 3;
        data.health = 42;
        data.items.Add(ItemType.Potion);
        SaveSystem.Save(data);
        SaveData loaded = SaveSystem.Load();
        Check(loaded.wave == 3 && loaded.health == 42 && loaded.items.Count == 1, "save/load roundtrip");
        SaveSystem.Delete();

        Log(errors == 0 ? "PASSED" : "FAILED, errors: " + errors);
        yield return new WaitForSeconds(1f);
        Application.Quit();
    }

    private void Check(bool ok, string what)
    {
        if (!ok) { errors++; }
        Log((ok ? "OK   " : "FAIL ") + what);
    }

    private void Log(string text)
    {
        Debug.Log("AUTOTEST " + text);
    }
}
