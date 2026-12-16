using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Виды предметов.
public enum ItemType { Potion, Glove, Energy }

// Инвентарь игрока: 4 ячейки.
// 1-4 — использовать предмет из ячейки, G — выбросить предмет из первой ячейки.
public class Inventory : MonoBehaviour
{
    [SerializeField] private int maxSlots = 4;
    [SerializeField] private GameObject[] pickupPrefabs; // по порядку ItemType: Potion, Glove, Energy
    [SerializeField] private AudioClip useSound;

    public List<ItemType> Items { get; private set; } = new List<ItemType>();
    public event Action OnChanged;

    private Health health;
    private PlayerCombat combat;
    private PlayerMovement movement;

    private void Awake()
    {
        health = GetComponent<Health>();
        combat = GetComponent<PlayerCombat>();
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Time.timeScale == 0f || health.IsDead) { return; }
        Keyboard kb = Keyboard.current;
        if (kb.digit1Key.wasPressedThisFrame) { Use(0); }
        if (kb.digit2Key.wasPressedThisFrame) { Use(1); }
        if (kb.digit3Key.wasPressedThisFrame) { Use(2); }
        if (kb.digit4Key.wasPressedThisFrame) { Use(3); }
        if (kb.gKey.wasPressedThisFrame) { Drop(0); }
    }

    // Добавить. Если места нет — false (предмет остаётся лежать).
    public bool Add(ItemType item)
    {
        if (Items.Count >= maxSlots) { return false; }
        Items.Add(item);
        OnChanged?.Invoke();
        return true;
    }

    // Убрать предмет из ячейки.
    public void Remove(int slot)
    {
        if (slot < 0 || slot >= Items.Count) { return; }
        Items.RemoveAt(slot);
        OnChanged?.Invoke();
    }

    // Выбросить: убираем из инвентаря и кладём предмет на землю перед собой.
    public void Drop(int slot)
    {
        if (slot >= Items.Count) { return; }
        ItemType item = Items[slot];
        Remove(slot);
        Vector3 pos = transform.position + transform.forward * 1.5f + Vector3.up * 0.5f;
        Instantiate(pickupPrefabs[(int)item], pos, Quaternion.identity);
        GameMessage.Show("Dropped " + item);
    }

    // Использовать предмет.
    public void Use(int slot)
    {
        if (slot >= Items.Count) { return; }
        ItemType item = Items[slot];

        if (item == ItemType.Potion)
        {
            if (health.Current == health.Max) { GameMessage.Show("Health is full"); return; }
            health.Heal(40);
            GameMessage.Show("Potion: +40 HP");
        }
        else if (item == ItemType.Glove)
        {
            StartCoroutine(GloveRoutine());
            GameMessage.Show("Power Glove: x2 damage for 10s");
        }
        else if (item == ItemType.Energy)
        {
            StartCoroutine(EnergyRoutine());
            GameMessage.Show("Energy: faster for 8s");
        }

        Remove(slot);
        if (useSound != null) { SoundFX.Play(useSound, transform.position); }
    }

    private IEnumerator GloveRoutine()
    {
        combat.DamageMultiplier = 2f;
        yield return new WaitForSeconds(10f);
        combat.DamageMultiplier = 1f;
    }

    private IEnumerator EnergyRoutine()
    {
        movement.SpeedBoost = 1.5f;
        yield return new WaitForSeconds(8f);
        movement.SpeedBoost = 1f;
    }

    // Для загрузки сохранения.
    public void SetItems(List<ItemType> items)
    {
        Items = new List<ItemType>(items);
        OnChanged?.Invoke();
    }
}
