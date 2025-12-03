using UnityEngine;

public class FullScreenBackground : MonoBehaviour
{
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        transform.localScale = Vector3.one;

        float width = sr.bounds.size.x;
        float height = sr.bounds.size.y;

        float worldHeight = Camera.main.orthographicSize * 2f;
        float worldWidth = worldHeight * Screen.width / Screen.height;

        Vector3 scale = transform.localScale;
        scale.x = worldWidth / width;
        scale.y = worldHeight / height;
        transform.localScale = scale;
    }
}
