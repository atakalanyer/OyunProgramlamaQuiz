using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Sadece top degdiginde sahneyi yeniden yukle
        if (other.GetComponent<BallController>() == null) return;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
