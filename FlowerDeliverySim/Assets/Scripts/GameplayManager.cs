
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    public TextMeshProUGUI flowersRemainingText;
    public TextMeshProUGUI flowersDeliveredLabel;
    public TextMeshProUGUI pointsLabel;
    public TextMeshProUGUI timeText;
    public TextMeshProUGUI pointAmount;
    public TextMeshProUGUI finalPointsText;

    int points;
    int flowersDelivered;

    CustomerSpawner customerSpawner;
    public GameObject gameOverContainer;

    public float gameDuration = 60f;
    float timeRemaining;

    bool gameOver = false;

    public AudioSource itemPickupSound;
    public AudioSource itemDeliveredSound;
    public AudioSource dropSound;
    public TextMeshProUGUI gameOverText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Time.timeScale = 1f;

        customerSpawner = FindObjectOfType<CustomerSpawner>();

        timeRemaining = gameDuration;

        gameOverContainer.SetActive(false);

        UpdateTimeText();
    }

    public void HandleFlowerDelivered()
    {
        flowersDelivered++;
        points += 10;

        UpdatePointsText();

        flowersRemainingText.text = flowersDelivered + "/" + customerSpawner.customerSpawnPoints.Count.ToString();

        itemDeliveredSound.pitch = Random.Range(0.9f, 1.1f);
        itemDeliveredSound.Play();

        if (flowersDelivered >= 10)
        {
            gameOverText.text = "You Win!";
            GameOver();
        }
    }

    private void Update()
    {
        if (gameOver)
        {
            if (Input.anyKeyDown)
            {
                Time.timeScale = 1f;
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }

            return;
        }

        timeRemaining -= Time.deltaTime;

        timeRemaining = Mathf.Max(0, timeRemaining);

        UpdateTimeText();

        // If time runs out, pause the game and show game over
        if (timeRemaining <= 0)
        {
            GameOver();
        }
    }

    void UpdatePointsText()
    {
        pointAmount.text = points.ToString();
    }

    void UpdateTimeText()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60);
        int seconds = Mathf.FloorToInt(timeRemaining % 60);

        timeText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void GameOver()
    {
        gameOver = true;

        // Pause the game
        Time.timeScale = 0f;

        //Display the final score
        finalPointsText.text = "Final Score: " + points.ToString();

        //Turn off the other Canvas Objects
        flowersRemainingText.gameObject.SetActive(false);
        pointAmount.gameObject.SetActive(false);
        timeText.gameObject.SetActive(false);
        flowersDeliveredLabel.gameObject.SetActive(false);
        pointsLabel.gameObject.SetActive(false);

        // Show game over container
        gameOverContainer.SetActive(true);
    }
}
