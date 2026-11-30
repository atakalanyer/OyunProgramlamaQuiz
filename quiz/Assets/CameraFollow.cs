using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;                          // Takip edilecek top
    [SerializeField] private Vector3 offset = new Vector3(0f, 5f, -8f); // Toptan uzaklik
    [SerializeField] private float smoothSpeed = 5f;                    // Yumusak takip hizi
    [SerializeField] private float rotateSpeed = 90f;                   // Ok tuslariyla donus hizi (derece/sn)

    private float yaw; // Kameranin top etrafindaki yatay acisi

    void LateUpdate()
    {
        if (target == null) return;

        // Sol/Sag ok tuslari: kamerayi topun etrafinda dondur
        float input = 0f;

#if ENABLE_INPUT_SYSTEM
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.rightArrowKey.isPressed) input += 1f;
            if (k.leftArrowKey.isPressed) input -= 1f;
        }
#else
        if (Input.GetKey(KeyCode.RightArrow)) input += 1f;
        if (Input.GetKey(KeyCode.LeftArrow)) input -= 1f;
#endif

        yaw += input * rotateSpeed * Time.deltaTime;

        // Offset'i yaw acisi kadar Y ekseninde cevir
        Vector3 rotatedOffset = Quaternion.Euler(0f, yaw, 0f) * offset;
        Vector3 desiredPosition = target.position + rotatedOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.LookAt(target);
    }
}
