using UnityEngine;

public class EnemyVehicle : MonoBehaviour
{
    public float speed = 4f;
    public int scoreValue = 10;

    private float bottomLimit = -6f;

    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < bottomLimit)
        {
            // Se esquivó → suma puntos
            ScoreManager.Instance.AddScore(scoreValue);
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        // Choque → resta puntos
        ScoreManager.Instance.SubtractScore(scoreValue);

        // Frenar temporalmente al jugador
        PlayerController p = other.GetComponent<PlayerController>();
        if (p != null)
            p.Crash(0.5f);  // medio segundo de freno

        Destroy(gameObject);
    }
}
