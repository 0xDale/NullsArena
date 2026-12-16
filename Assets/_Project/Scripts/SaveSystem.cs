using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Что сохраняем: номер волны, здоровье и предметы.
[System.Serializable]
public class SaveData
{
    public int wave;
    public int health;
    public List<ItemType> items = new List<ItemType>();
}

// Сохранение и загрузка в файл save.json (формат JSON).
// static — вызываем из любого скрипта без ссылки: SaveSystem.Save(data).
public static class SaveSystem
{
    // Application.persistentDataPath — папка, куда игре можно писать файлы
    // (на Windows: AppData/LocalLow/<компания>/<игра>).
    private static string FilePath => Path.Combine(Application.persistentDataPath, "save.json");

    // Главное меню ставит true, когда нажали Continue.
    public static bool LoadRequested;

    public static bool HasSave => File.Exists(FilePath);

    public static void Save(SaveData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(FilePath, json);
    }

    public static SaveData Load()
    {
        if (!HasSave) { return null; }
        string json = File.ReadAllText(FilePath);
        return JsonUtility.FromJson<SaveData>(json);
    }

    public static void Delete()
    {
        if (HasSave) { File.Delete(FilePath); }
    }
}
