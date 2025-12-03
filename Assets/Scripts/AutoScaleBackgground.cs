using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class AutoScaleBackground : MonoBehaviour
{
    private void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        float spriteWidth = sr.sprite.bounds.size.x;
        float spriteHeight = sr.sprite.bounds.size.y;

        float worldHeight = Camera.main.orthographicSize * 2f;
        float worldWidth = worldHeight * Screen.width / Screen.height;

        Vector3 scale = transform.localScale;

        scale.x = worldWidth / spriteWidth;
        scale.y = worldHeight / spriteHeight;

        transform.localScale = scale;
    }
}
