using UnityEngine;

public class ScrollSpeedManager : MonoBehaviour
{
    public float speed = 0f;
    public float maxSpeed = 8f;
    public float acceleration = 10f;
    public float deceleration = 6f;

    public InfiniteScroller[] roads;

    // NUEVO: bandera para saber si está acelerando por botón táctil
    [HideInInspector] public bool isAccelerating = false;

    void Update()
    {
#if UNITY_STANDALONE || UNITY_EDITOR
        // 🔹 Modo PC (solo en editor / Windows)
        if (Input.GetKey(KeyCode.Space))
            isAccelerating = true;
        else if (Input.GetKeyUp(KeyCode.Space))
            isAccelerating = false;
#endif

        // 🔸 Lógica compartida (PC + Android)
        if (isAccelerating)
            speed += acceleration * Time.deltaTime;
        else
            speed -= deceleration * Time.deltaTime;

        speed = Mathf.Clamp(speed, 0, maxSpeed);

        foreach (InfiniteScroller r in roads)
            r.speed = speed;
    }

    // 🔹 LLAMADAS PARA BOTONES DE ANDROID
    public void StartAccelerating()
    {
        isAccelerating = true;
    }

    public void StopAccelerating()
    {
        isAccelerating = false;
    }
}
