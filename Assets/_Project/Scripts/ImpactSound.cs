using UnityEngine;

// Реакция на столкновение: если предмет ударился достаточно сильно — звук стука.
// Вешается на ящики и бочки с Rigidbody.
public class ImpactSound : MonoBehaviour
{
    [SerializeField] private AudioClip sound;
    [SerializeField] private float minSpeed = 2f;

    private void OnCollisionEnter(Collision collision)
    {
        // relativeVelocity — с какой скоростью столкнулись два объекта.
        if (collision.relativeVelocity.magnitude > minSpeed && sound != null)
        {
            float volume = Mathf.Clamp01(collision.relativeVelocity.magnitude / 10f);
            SoundFX.Play(sound, transform.position, volume);
        }
    }
}
