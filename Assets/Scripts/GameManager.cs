using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject pauseMenu;
    public GameObject winScreen;

    public TextMeshProUGUI winScoreText;

    private bool isPaused = false;
    private bool gameEnded = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        //con la carga de la escena comienza el sonido de trafico
        AudioManager.Instance.PlayMusicLoop(AudioManager.Instance.trafficLoop);
        // 🔥 FIX IMPORTANTE:
        gameEnded = false;
        isPaused = false;

        // Por seguridad, dejar los menús apagados:
        if (pauseMenu != null) pauseMenu.SetActive(false);
        if (winScreen != null) winScreen.SetActive(false);

        Time.timeScale = 1f; // Asegura que el juego arranca sin estar frenado
    }


    void Update()
    {
        if (gameEnded) return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
    }

    //public void PauseGame()
    //{
    //    isPaused = true;
    //    Time.timeScale = 0f;
    //    pauseMenu.SetActive(true);
    //}

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseMenu.SetActive(false);
    }

    public void WinGame()
    {
        if (gameEnded) return;

        gameEnded = true;
        Time.timeScale = 0f;

        winScoreText.text = "Tu Puntaje es: " + ScoreManager.Instance.GetScore();
        winScreen.SetActive(true);
    }

    public void Retry()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
