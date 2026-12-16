using UnityEngine;

// Батут: всё, что на него наступило (игрок, ящик), подбрасывает вверх.
public class JumpPad : MonoBehaviour
{
    [SerializeField] private float force = 12f;
    [SerializeField] private AudioClip bounceSound;

    private void OnTriggerEnter(Collider other)
    {
        Rigidbody body = other.attachedRigidbody;
        if (body == null || body.isKinematic) { return; }

        // Заменяем вертикальную скорость, чтобы прыжок был всегда одинаковым.
        body.linearVelocity = new Vector3(body.linearVelocity.x, force, body.linearVelocity.z);
        if (bounceSound != null) { SoundFX.Play(bounceSound, transform.position); }
    }
}
