using UnityEngine;

public class MenuAudioStarter : MonoBehaviour
{
    private void Start()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.menuStartSfx);
        }
    }
}
