using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Rigidbody))]
public class BallController : MonoBehaviour
{
    [SerializeField] private float speed = 20f;

    [SerializeField] private Transform cam; // Bos birakirsan MainCamera tag'li kamera kullanilir

    private Rigidbody rb;
    private Vector3 moveInput;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if (cam == null && Camera.main != null)
            cam = Camera.main.transform;

        if (cam == null)
            Debug.LogError("BallController: Kamera bulunamadi! Inspector'daki Cam alanina kamerayi surukle.", this);
        else
            Debug.Log("BallController kamera olarak '" + cam.name + "' objesini kullaniyor.", this);

        rb.isKinematic = false;
        rb.useGravity = true;
    }

    void Update()
    {
        float h = 0f;
        float v = 0f;

#if ENABLE_INPUT_SYSTEM
        // Yeni Input System (Unity 6 varsayilani)
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.dKey.isPressed) h += 1f;
            if (k.aKey.isPressed) h -= 1f;
            if (k.wKey.isPressed) v += 1f;
            if (k.sKey.isPressed) v -= 1f;
        }
#else
        // Eski Input Manager (ok tuslari kamerayi dondurdugu icin sadece WASD okunur)
        if (Input.GetKey(KeyCode.D)) h += 1f;
        if (Input.GetKey(KeyCode.A)) h -= 1f;
        if (Input.GetKey(KeyCode.W)) v += 1f;
        if (Input.GetKey(KeyCode.S)) v -= 1f;
#endif

        if (cam == null) return;

        // Kameranin ileri ve sag yonunu yere yatay duzleme indir
        Vector3 camForward = cam.forward;
        Vector3 camRight = cam.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // W kameranin baktigi yone, D kameranin sagina gider
        moveInput = (camForward * v + camRight * h).normalized;
    }

    void FixedUpdate()
    {
        rb.AddForce(moveInput * speed, ForceMode.Force);
    }
}
