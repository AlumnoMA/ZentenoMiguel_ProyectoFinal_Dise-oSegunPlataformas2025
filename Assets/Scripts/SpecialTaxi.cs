using UnityEngine;

public class SpecialTaxi : MonoBehaviour
{
    public float speed = 10f;
    private bool counted = false;

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);

        if (transform.position.y > 6f)
            Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (!counted)
        {
            // SUMAR PUNTOS AL USUARIO
            ScoreManager.Instance.AddScore(50);

            counted = true;
        }

        Destroy(gameObject);
    }
}
