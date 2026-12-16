using UnityEngine;

// Разбиваемый ящик: у него есть Health. Здоровье кончилось — ящик разлетается на куски,
// и из него может выпасть предмет.
[RequireComponent(typeof(Health))]
public class Breakable : MonoBehaviour
{
    [SerializeField] private GameObject piecePrefab;   // кусок ящика (маленький кубик с Rigidbody)
    [SerializeField] private int pieces = 6;
    [SerializeField] private GameObject[] dropItems;
    [SerializeField] private AudioClip breakSound;

    private void Awake()
    {
        GetComponent<Health>().OnDied += Break;
    }

    private void Break()
    {
        // Куски разлетаются во все стороны.
        for (int i = 0; i < pieces; i++)
        {
            Vector3 pos = transform.position + Random.insideUnitSphere * 0.3f;
            GameObject piece = Instantiate(piecePrefab, pos, Random.rotation);
            piece.GetComponent<Rigidbody>().AddExplosionForce(250f, transform.position, 2f);
            Destroy(piece, 3f);
        }

        if (dropItems.Length > 0)
        {
            Instantiate(dropItems[Random.Range(0, dropItems.Length)], transform.position + Vector3.up * 0.3f, Quaternion.identity);
        }

        if (breakSound != null) { SoundFX.Play(breakSound, transform.position); }
        Destroy(gameObject);
    }
}
