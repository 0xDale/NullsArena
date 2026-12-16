using UnityEngine;
using UnityEngine.UI;

// Сообщение по центру экрана на пару секунд ("Wave 2", "Picked up Potion").
public class GameMessage : MonoBehaviour
{
    [SerializeField] private Text messageText;

    private static GameMessage instance; // один на сцену, чтобы звать из любого скрипта
    private float hideTime;

    private void Awake()
    {
        instance = this;
        messageText.text = "";
    }

    private void Update()
    {
        if (Time.unscaledTime > hideTime) { messageText.text = ""; }
    }

    public static void Show(string text)
    {
        if (instance == null) { return; }
        instance.messageText.text = text;
        instance.hideTime = Time.unscaledTime + 2.5f;
    }
}
