using UnityEngine;

// Проигрывание коротких звуков (удар, подбор, нокаут).
// Стандартный AudioSource.PlayClipAtPoint делает звук полностью 3D,
// и издалека камеры его почти не слышно. Здесь звук наполовину 2D —
// слышно всегда, но немного чувствуется, с какой стороны.
public static class SoundFX
{
    public static void Play(AudioClip clip, Vector3 position, float volume = 1f)
    {
        if (clip == null) { return; }

        GameObject go = new GameObject("Sound_" + clip.name);
        go.transform.position = position;

        AudioSource source = go.AddComponent<AudioSource>();
        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0.3f;              // 0 — обычный 2D-звук, 1 — полностью 3D
        source.pitch = Random.Range(0.92f, 1.08f); // чуть разная высота, чтобы удары не звучали одинаково
        source.Play();

        Object.Destroy(go, clip.length + 0.2f); // удаляем, когда доиграл
    }
}
