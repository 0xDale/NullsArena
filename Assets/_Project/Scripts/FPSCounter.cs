using UnityEngine;
using UnityEngine.InputSystem;

// Анализ производительности (лаба 17): F3 показывает FPS и время кадра.
// FPS считаем не каждый кадр, а среднее за полсекунды — так цифра не прыгает.
public class FPSCounter : MonoBehaviour
{
    [SerializeField] private bool show = false;

    private float timer;
    private int frames;
    private float fps;
    private float worstFrameMs; // самый медленный кадр за полсекунды
    private float maxMs;
    private GUIStyle style;

    private void Update()
    {
        if (Keyboard.current.f3Key.wasPressedThisFrame) { show = !show; }

        frames++;
        timer += Time.unscaledDeltaTime;
        maxMs = Mathf.Max(maxMs, Time.unscaledDeltaTime * 1000f);

        if (timer >= 0.5f)
        {
            fps = frames / timer;
            worstFrameMs = maxMs;
            frames = 0;
            timer = 0f;
            maxMs = 0f;
        }
    }

    // OnGUI — самый простой способ вывести текст поверх игры без Canvas.
    private void OnGUI()
    {
        if (!show) { return; }

        if (style == null)
        {
            style = new GUIStyle(GUI.skin.label);
            style.fontSize = 18;
            style.fontStyle = FontStyle.Bold;
        }

        // Зелёный — всё хорошо, жёлтый — терпимо, красный — тормозит.
        style.normal.textColor = fps >= 55 ? Color.green : fps >= 30 ? Color.yellow : Color.red;

        string text = "FPS: " + fps.ToString("0") +
                      "\nframe: " + (1000f / Mathf.Max(fps, 1f)).ToString("0.0") + " ms" +
                      "\nworst: " + worstFrameMs.ToString("0.0") + " ms" +
                      "\nobjects: " + FindObjectsByType<Renderer>().Length + " renderers";
        GUI.Label(new Rect(Screen.width - 230, 90, 220, 100), text, style);
    }
}
