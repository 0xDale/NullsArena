using UnityEngine;
using UnityEngine.UI;

// Полоска здоровья над головой врага. Всегда повёрнута к камере.
public class EnemyHealthBar : MonoBehaviour
{
    [SerializeField] private Health health;
    [SerializeField] private Image fill;

    private void Start()
    {
        health.OnChanged += UpdateBar;
        UpdateBar();
    }

    private void UpdateBar()
    {
        fill.fillAmount = (float)health.Current / health.Max;
        // Полоску показываем, только если врага уже ударили.
        gameObject.SetActive(health.Current < health.Max && !health.IsDead);
    }

    private void LateUpdate()
    {
        transform.rotation = Camera.main.transform.rotation;
    }
}
