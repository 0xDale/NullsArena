using UnityEngine;

// Зона под ареной: упал вниз — игрок теряет здоровье и возвращается на точку старта.
// Ящики и враги, упавшие вниз, просто исчезают.
public class KillZone : MonoBehaviour
{
    [SerializeField] private Transform respawnPoint;
    [SerializeField] private int damage = 25;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Rigidbody body = other.attachedRigidbody;
            body.linearVelocity = Vector3.zero;
            body.position = respawnPoint.position;
            other.GetComponent<Health>().TakeDamage(damage, respawnPoint.position);
            GameMessage.Show("You fell off! -" + damage + " HP");
        }
        else if (other.CompareTag("Enemy"))
        {
            Health h = other.GetComponent<Health>();
            h.TakeDamage(h.Current, transform.position); // нокаут
        }
        else if (other.attachedRigidbody != null)
        {
            Destroy(other.attachedRigidbody.gameObject);
        }
    }
}
