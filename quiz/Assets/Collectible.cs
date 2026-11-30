using UnityEngine;

public class Collectible : MonoBehaviour
{
    [SerializeField] private int points = 1;
    [SerializeField] private float rotateSpeed = 90f;

    void Update()
    {
        // Objeyi kendi etrafinda dondur
        transform.Rotate(0f, rotateSpeed * Time.deltaTime, 0f, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        // Sadece top (BallController) toplayabilir
        if (other.GetComponent<BallController>() == null) return;

        ScoreManager.Instance.AddScore(points);
        Destroy(gameObject);
    }
}
