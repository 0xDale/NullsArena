using UnityEngine;
using UnityEngine.InputSystem;

// Камера от третьего лица: мышь крутит камеру вокруг игрока, колесо — приближает.
// Если между игроком и камерой стена — камера подъезжает ближе, чтобы не смотреть сквозь неё.
public class ThirdPersonCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float distance = 4.5f;
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 7f;
    [SerializeField] private float height = 1.3f;     // смотрим на грудь, а не на ноги
    [SerializeField] private float sensitivity = 0.15f;
    [SerializeField] private LayerMask wallMask = ~0;

    private float yaw;
    private float pitch = 15f;

    private void Start()
    {
        yaw = target.eulerAngles.y;
    }

    private void LateUpdate()
    {
        // Мышь крутит камеру, только когда курсор захвачен (не в меню).
        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue();
            yaw += mouse.x * sensitivity;
            pitch -= mouse.y * sensitivity;
            pitch = Mathf.Clamp(pitch, -10f, 60f);

            float scroll = Mouse.current.scroll.ReadValue().y;
            distance = Mathf.Clamp(distance - scroll * 0.005f, minDistance, maxDistance);
        }

        Vector3 lookPoint = target.position + Vector3.up * height;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 wanted = lookPoint - rotation * Vector3.forward * distance;

        // Луч от игрока к камере: упёрлись в стену — ставим камеру перед стеной.
        if (Physics.Linecast(lookPoint, wanted, out RaycastHit hit, wallMask, QueryTriggerInteraction.Ignore))
        {
            wanted = hit.point + hit.normal * 0.2f;
        }

        transform.position = wanted;
        transform.LookAt(lookPoint);
    }
}
