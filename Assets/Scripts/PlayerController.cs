using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    public float horizontalSpeed = 5f;         // sensibilidad del movimiento con el acelerómetro
    public float leftLimit = -2.5f;
    public float rightLimit = 2.5f;

    [Header("Frenado por Choque")]
    public float speed = 6f;
    private float originalSpeed;
    private bool isSlowed = false;
    private float slowTimer = 0f;

    private void Start()
    {
        originalSpeed = speed;

        // Activar acelerómetro
        Input.gyro.enabled = true;
    }

    void Update()
    {
#if UNITY_STANDALONE || UNITY_WEBGL
        // Permitir controles de teclado cuando jugás en PC
        float move = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * move * speed * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
            AudioManager.Instance.PlaySFX(AudioManager.Instance.honkSfx);

#else
        // --- ANDROID: Mover con acelerómetro ---
        float tilt = Input.acceleration.x;

        // Suavizado
        float smoothedTilt = Mathf.Lerp(0, tilt, 0.8f);

        transform.Translate(Vector3.right * smoothedTilt * horizontalSpeed * Time.deltaTime);
#endif

        // Limitar al carril
        float x = Mathf.Clamp(transform.position.x, leftLimit, rightLimit);
        transform.position = new Vector3(x, transform.position.y, transform.position.z);

        // Frenado temporal por choque
        if (isSlowed)
        {
            slowTimer -= Time.deltaTime;
            if (slowTimer <= 0)
            {
                speed = originalSpeed;
                isSlowed = false;
            }
        }
    }

    public void Crash(float tiempoFrenado)
    {
        speed = 0;
        isSlowed = true;
        slowTimer = tiempoFrenado;
    }
}
