using UnityEngine;
using UnityEngine.SceneManagement;

public class InfiniteScroller : MonoBehaviour
{
    public float speed;
    public Transform otherRoad;

    public bool useLimitedLoops = false;
    public int maxLoops = 6;

    private int loopCount = 0;
    private float height;

    private bool finishTriggered = false;

    private void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        if (sr != null && sr.sprite != null)
        {
            height = sr.sprite.bounds.size.y * transform.localScale.y;
        }
        else
        {
            height = 10f; // Fallback
        }

        finishTriggered = false;
    }

    void Update()
    {
        if (finishTriggered) return;

        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (useLimitedLoops && loopCount >= maxLoops)
        {
            TriggerFinish();
            return;
        }

        if (transform.position.y <= -height)
        {
            transform.position = new Vector3(
                transform.position.x,
                otherRoad.position.y + height,
                transform.position.z
            );

            loopCount++;
        }
    }

    void TriggerFinish()
    {
        if (finishTriggered) return;
        finishTriggered = true;

        speed = 0f;

        if (otherRoad != null)
        {
            var otherScroller = otherRoad.GetComponent<InfiniteScroller>();
            if (otherScroller != null)
                otherScroller.speed = 0f;
        }

        var spawners = FindObjectsOfType<MonoBehaviour>();
        foreach (var s in spawners)
        {
            if (s.GetType().Name == "TrafficManager")
                s.enabled = false;
        }

        GameManager.Instance.WinGame();
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
