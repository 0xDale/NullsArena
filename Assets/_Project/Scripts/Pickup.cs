using UnityEngine;

// Предмет на земле: крутится и покачивается. Игрок подошёл — предмет в инвентарь.
// Нужен Collider с галкой Is Trigger.
public class Pickup : MonoBehaviour
{
    [SerializeField] private ItemType type;
    [SerializeField] private AudioClip pickupSound;

    private Vector3 startPos;

    private void Start()
    {
        startPos = transform.position;
    }

    private void Update()
    {
        transform.Rotate(0, 90f * Time.deltaTime, 0);
        transform.position = startPos + Vector3.up * Mathf.Sin(Time.time * 2f) * 0.15f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) { return; }

        Inventory inventory = other.GetComponent<Inventory>();
        if (inventory.Add(type))
        {
            GameMessage.Show("Picked up " + type);
            if (pickupSound != null) { SoundFX.Play(pickupSound, transform.position); }
            Destroy(gameObject);
        }
        else
        {
            GameMessage.Show("Inventory full! Press G to drop");
        }
    }
}
