using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главный по игре: состояния (играем / пауза / проиграли / победили),
// сохранение и загрузка, громкость.
public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Paused, GameOver, Victory }
    public GameState State { get; private set; } = GameState.Playing;

    [SerializeField] private Health playerHealth;
    [SerializeField] private Inventory playerInventory;
    [SerializeField] private WaveManager waves;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private Text gameOverText;
    [SerializeField] private Slider volumeSlider;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Text pauseStatusText; // строка в меню паузы: "Game saved" и т.п.

    private void Start()
    {
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        gameOverPanel.SetActive(false);
        victoryPanel.SetActive(false);
        LockCursor(true);

        // Громкость хранится между запусками.
        AudioListener.volume = PlayerPrefs.GetFloat("Volume", 0.8f);
        volumeSlider.value = AudioListener.volume;
        volumeSlider.onValueChanged.AddListener(SetVolume);

        playerHealth.OnDied += OnPlayerDied;
        waves.OnWaveStarted += SaveGame;
        waves.OnAllWavesCleared += Win;

        // Continue из меню — загружаем сохранение. Иначе новая игра с 1-й волны.
        int startWave = 1;
        if (SaveSystem.LoadRequested && SaveSystem.HasSave)
        {
            SaveData data = SaveSystem.Load();
            startWave = data.wave;
            playerHealth.SetMax(playerHealth.Max, data.health);
            playerInventory.SetItems(data.items);
            GameMessage.Show("Game loaded");
        }
        SaveSystem.LoadRequested = false;
        waves.StartFrom(startWave);
    }

    private void Update()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (State == GameState.Playing) { Pause(); }
            else if (State == GameState.Paused) { Resume(); }
        }
    }

    public void Pause()
    {
        State = GameState.Paused;
        Time.timeScale = 0f;
        pausePanel.SetActive(true);
        LockCursor(false);
        pauseStatusText.text = SaveSystem.HasSave ? "Save slot: wave " + SaveSystem.Load().wave : "Save slot: empty";
    }

    public void Resume()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        LockCursor(true);
    }

    // Сохраняем в начале каждой волны.
    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.wave = waves.CurrentWave;
        data.health = playerHealth.Current;
        data.items = playerInventory.Items;
        SaveSystem.Save(data);

        int best = PlayerPrefs.GetInt("BestWave", 0);
        if (waves.CurrentWave > best) { PlayerPrefs.SetInt("BestWave", waves.CurrentWave); }
    }

    // Кнопка SAVE в меню паузы.
    public void SaveButton()
    {
        SaveGame();
        pauseStatusText.text = "Game saved: wave " + waves.CurrentWave + ", HP " + playerHealth.Current;
    }

    // Кнопка LOAD в меню паузы: перезапускаем сцену и берём данные из файла.
    public void LoadButton()
    {
        if (!SaveSystem.HasSave)
        {
            pauseStatusText.text = "No save file yet";
            return;
        }
        RetryWave();
    }

    private void OnPlayerDied()
    {
        State = GameState.GameOver;
        StartCoroutine(ShowGameOver());
    }

    // Даём посмотреть на нокаут, потом показываем экран.
    private IEnumerator ShowGameOver()
    {
        yield return new WaitForSeconds(2.5f);
        gameOverText.text = "KNOCKED OUT on wave " + waves.CurrentWave + "\nBest: wave " + PlayerPrefs.GetInt("BestWave", 0);
        gameOverPanel.SetActive(true);
        LockCursor(false);
    }

    private void Win()
    {
        State = GameState.Victory;
        SaveSystem.Delete(); // игра пройдена — сохранение больше не нужно
        PlayerPrefs.SetInt("BestWave", waves.TotalWaves);
        playerAnimator.SetTrigger("Victory");
        StartCoroutine(ShowVictory());
    }

    private IEnumerator ShowVictory()
    {
        yield return new WaitForSeconds(3f);
        victoryPanel.SetActive(true);
        LockCursor(false);
    }

    public void SetVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("Volume", value);
    }

    // Continue после поражения — с начала той же волны.
    public void RetryWave()
    {
        SaveSystem.LoadRequested = true;
        Restart();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }

    private void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }
}
