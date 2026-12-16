using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Главное меню: New Game, Continue (если есть сохранение), Quit.
public class MainMenu : MonoBehaviour
{
    [SerializeField] private Button continueButton;
    [SerializeField] private Text bestText;

    private void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        AudioListener.volume = PlayerPrefs.GetFloat("Volume", 0.8f);

        continueButton.interactable = SaveSystem.HasSave;
        bestText.text = "Best: wave " + PlayerPrefs.GetInt("BestWave", 0);
    }

    public void NewGame()
    {
        SaveSystem.Delete();
        SaveSystem.LoadRequested = false;
        SceneManager.LoadScene("Arena");
    }

    public void Continue()
    {
        SaveSystem.LoadRequested = true;
        SceneManager.LoadScene("Arena");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
