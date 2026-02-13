using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.EventSystems;
using System.Threading;
public class GameSessionManager : MonoBehaviour
{
    public static GameSessionManager Instance { get; private set; }

    [Header("Coin & Score")]
    private int currentCoins = 0;
    private int totalCoins = 0;
    public float scorePerSecond = 10f;
    private int currentScore = 0;
    private float scoreTimer = 0f;
    public int highScore = 0;
    private bool isScoring = false;
    private bool isGameOver = false;


    [Header("UI")]
    public Text coinsText;
    public Text scoreText;
    public Text finalScoreText;
    public Text highScoreText;
    public Text MainMenuTotalCoinsText;
    public Text MainMenuHighscoreText;
    public GameObject gameOverPanel;

    [Header("PauseUI")]
    public GameObject pauseMenuUI;
    //public Button pauseButton;
    //public Button resumeButton;
    public Text countdownText;

    [Header("GameStart")]
    public GameObject MainMenuCanvas;
    public GameObject GameUI;

    public bool gameStarted = false;
    public RunPlayerController[] playerControllers;
    public Animator[] playerAnimator;





    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //  DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

    }
    public void Start()
    {
        totalCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        highScore = PlayerPrefs.GetInt("HighScore", 0);

        currentCoins = 0;
        currentScore = 0;
        scoreTimer = 0f;
        isScoring = false;
        isGameOver = false;

        for (int i = 0; i < playerControllers.Length; i++)
        {
            playerControllers[i].moveForwardSpeed = 0f;
            playerControllers[i].enabled = false;
            playerAnimator[i] = playerControllers[i].GetComponent<Animator>();
        }

        foreach (var controller in playerControllers)
        {
            if (controller != null)
                controller.moveForwardSpeed = 0f;
        }

        MainMenuCanvas.SetActive(true);
        GameUI.SetActive(false);
        countdownText.gameObject.SetActive(false);

        UpdateUI();
    }

    private void Update()
    {
        if (!gameStarted)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            if (Input.GetMouseButtonDown(0) && !EventSystem.current.IsPointerOverGameObject())
            {
                StartGame();
            }

#endif
        }
        if (isScoring && !isGameOver)
        {
            scoreTimer += Time.deltaTime;
            float interval = 1f / scorePerSecond;
            

            while (scoreTimer >= interval)
            {
                currentScore += 1;
                scoreTimer -= interval;   
            }
                UpdateUI();
            
        }
    }
    public void AddCoins(int amount)
    {
        currentCoins += amount;
        totalCoins += amount;

        PlayerPrefs.SetInt("LastRunCoins", currentCoins);
        PlayerPrefs.SetInt("TotalCoins", totalCoins);

        UpdateUI();
    }
    public void GameOver()
    {
        if (isGameOver)
            return;
        isGameOver = true;
        StopScoring();

        
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
        UpdateUI();
        gameOverPanel.SetActive(true);
        foreach (var controller in playerControllers)
        {
            if (controller != null)
                controller.moveForwardSpeed = 0f;
        }
    }

    public void StopScoring() => isGameOver = true;

    private void StartGame()
    {
        gameStarted = true;
        isScoring = true;

        for (int i = 0; i < playerControllers.Length; i++)
        {
            playerControllers[i].enabled = true;
            playerControllers[i].moveForwardSpeed = 8f;
            if (playerAnimator[i] != null)
                playerAnimator[i].SetBool("gameStart", true);
        }

        MainMenuCanvas.SetActive(false);
        GameUI.SetActive(true);
    }
    public void RetryGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        isScoring = false;
        pauseMenuUI.SetActive(true);
    }

    public void ResumeGame()
    {
        pauseMenuUI.SetActive(false);
        StartCoroutine(ResumeCountdown());
    }

    private IEnumerator ResumeCountdown()
    {
        countdownText.gameObject.SetActive(true);
        int countdown = 3;
        while (countdown > 0)
        {
            countdownText.text = countdown.ToString();
            yield return new WaitForSecondsRealtime(1f);
            countdown--;
            countdownText.text = countdown.ToString();
        }
        countdownText.text = "Go!";
        yield return new WaitForSecondsRealtime(1f);
        countdownText.text = "";
        Time.timeScale = 1f;
        isScoring = true;
    }
    private void UpdateUI()
    {
        coinsText.text = currentCoins.ToString();
        scoreText.text = currentScore.ToString();
        highScoreText.text = highScore.ToString(); 
        finalScoreText.text = currentScore.ToString();

        MainMenuTotalCoinsText.text = totalCoins.ToString();
        MainMenuHighscoreText.text = highScore.ToString();
    }
}
