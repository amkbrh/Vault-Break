using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public float timeLeft = 60f;
    public TMP_Text timerText;
    public TMP_Text keycardCounter;
    public Image redcardicon;
    public Image bluecardicon;
    public Image greencardicon;


    public GameObject winPanel;
    public GameObject losePanel;
    public GameObject mainMenu;
    public GameObject pauseMenu;

    public SoundManager soundManager;
    public Image timerBar;

    private int keycards = 0;
    private bool gameOver = false;
    private bool paused = false;
    private bool started = false;

    void Start()
    {
        Time.timeScale = 0;
        mainMenu.SetActive(true);
        winPanel.SetActive(false);
        losePanel.SetActive(false);
        pauseMenu.SetActive(false);

        redcardicon.enabled = false;
        bluecardicon.enabled = false;
        greencardicon.enabled = false;

        keycardCounter.text = "0 / 3";
        timerText.text = "TIME: " + Mathf.CeilToInt(timeLeft);
    }

    void Update()
    {
        if (gameOver || !started)
            return;

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (paused)
                ResumeGame();
            else
                PauseGame();
        }

        if (paused)
            return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 10f)
        {
            timerText.color = Color.red;
            timerBar.color = Color.red;
        }

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            gameOver = true;
            losePanel.SetActive(true);
            soundManager.PlayLose();
            Time.timeScale = 0;
        }

        timerText.text = (Mathf.CeilToInt(timeLeft) / 60).ToString("00") + ":" + (Mathf.CeilToInt(timeLeft) % 60).ToString("00");
        timerBar.fillAmount = timeLeft / 60f;
    }

    public void StartGame()
    {
        started = true;
        mainMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void PauseGame()
    {
        paused = true;
        pauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void ResumeGame()
    {
        paused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void CollectKeycard()
    {
        keycards++;
        keycardCounter.text = keycards + " / 3";

        if (keycards == 1)
            redcardicon.enabled = true;

        if (keycards == 2)
            bluecardicon.enabled = true;

        if (keycards == 3)
            greencardicon.enabled = true;
    }

    public void Win()
    {
        if (gameOver || !started || keycards < 3)
            return;

        gameOver = true;
        winPanel.SetActive(true);
        soundManager.PlayWin();
        Time.timeScale = 0;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}
