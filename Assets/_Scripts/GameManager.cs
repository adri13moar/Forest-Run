using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.VisualScripting;
using UnityEngine.Assertions.Must;

public class GameManager : MonoBehaviour
{
    private PlayerControllerLateralScroll playerLateralScrollScript;
    private DodgeObstaclesUIHandler dodgeObstaclesUIHandlerScript;
    private AudioManager audioManagerScript;
    [SerializeField] private GameObject[] obstaclePrefab;
    [SerializeField] private GameObject[] powerupPrefab;
    [SerializeField] private GameObject gameTitleScreen;
    [SerializeField] public TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI yourScoreText;
    [SerializeField] private TextMeshProUGUI yourSpeedText;
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;
    private float rightLeftSpawnLimit = 12f;
    private Vector3 horizonSpawnPosition = new Vector3(550f, 3f, 0f);
    private List<float> recentSpawnPositionsZ = new List<float>();
    private float minSeparationZ = 3f;
    [SerializeField] private float obstacleSpawnMinTime = 1f;
    [SerializeField] private float obstacleSpawnMaxTime = 3f;
    [SerializeField] private float obstacleSpawnReductionRate = 0.25f;
    private float obstacleCurrentSpawnTime;
    private float obstacleQuantityMinSpawn = 2f;
    private float obstacleQuantityMaxSpawn = 4f;
    [SerializeField] private float powerupSpawnMinTime = 10f;
    [SerializeField] private float powerupSpawnMaxTime = 15f;
    private float increaseDifficultyTime = 5f;
    private int difficulty = 1;
    [SerializeField] private float horizonSpeed = 50f;
    [SerializeField] private float maxHorizonSpeed = 200f;
    [SerializeField] private float modHorizonSpeed = 30f;
    private float speedMultiplier = 1.1f;
    private float modSpeedMultiplier = 0.9f;
    private int score;
    [SerializeField] private int obtainedPointsPerTime = 5;
    private bool gameOver = false;
    private bool isGameActive = false;
    [SerializeField] private Image fuelCurrentBar;
    [SerializeField] private Image bombIndicator;

    public float GetIncreaseDifficultyTime()
    {
        return increaseDifficultyTime;
    }

    public float GetHorizonSpeed()
    {
        return horizonSpeed;
    }

    public float GetModHorizonSpeed()
    {
        return modHorizonSpeed;
    }

    public float GetObstacleCurrentSpawnRate()
    {
        return obstacleCurrentSpawnTime;
    }

    public bool GetGameOver()
    {
        return gameOver;
    }

    public bool GetIsGameActive()
    {
        return isGameActive;
    }


    void Start()
    {
        GameObject playerObject = GameObject.FindWithTag("Player");
        playerLateralScrollScript = playerObject.GetComponent<PlayerControllerLateralScroll>();
        GameObject canvasObject = GameObject.Find("Canvas");
        dodgeObstaclesUIHandlerScript = canvasObject.GetOrAddComponent<DodgeObstaclesUIHandler>();
        GameObject audioManager = GameObject.Find("AudioManager");
        audioManagerScript = audioManager.GetComponent<AudioManager>();

        dodgeObstaclesUIHandlerScript.gameTitleScreen.SetActive(true);
        dodgeObstaclesUIHandlerScript.mainMenuButton.SetActive(true);
    }

    void Update()
    {
        UpdateUI();
        if (playerLateralScrollScript.GetIsCarDestroyed() && isGameActive)
        {
            GameOverProcedure();
        }
    }

    public void StartGame()
    {
        //dodgeObstaclesUIHandlerScript.ShowUI();
        //dodgeObstaclesUIHandlerScript.mainMenuButton.SetActive(false);

        isGameActive = true;
        playerLateralScrollScript.fuelCurrent = playerLateralScrollScript.GetFuelMax();
        playerLateralScrollScript.regularDirtParticles.SetActive(true);
        obstacleCurrentSpawnTime = obstacleSpawnMaxTime;

        StartCoroutine(SpawnObstaclesRoutine());
        StartCoroutine(SpawnPowerupsRoutine());
        StartCoroutine(IncreaseScore());

        InvokeRepeating(nameof(IncreaseSpeed), increaseDifficultyTime, increaseDifficultyTime);
        InvokeRepeating(nameof(IncreaseObstacleSpawnRate), increaseDifficultyTime, increaseDifficultyTime);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator SpawnObstaclesRoutine()
    {
        while (!gameOver)
        {
            SpawnRandomObstacle();
            yield return new WaitForSeconds(obstacleCurrentSpawnTime);
        }
    }

    IEnumerator SpawnPowerupsRoutine()
    {
        yield return new WaitForSeconds(powerupSpawnMinTime);
        while (!gameOver)
        {
            SpawnPowerup();
            float waitTime = Random.Range(powerupSpawnMinTime, powerupSpawnMaxTime);

            yield return new WaitForSeconds(waitTime);
        }
    }

    public void SpawnRandomObstacle()
    {
        if (!gameOver)
        {
            int obstaclesQuantity = (int)GetRandomNumber(obstacleQuantityMinSpawn, obstacleQuantityMaxSpawn);

            for (int i = 0; i < obstaclesQuantity; i++)
            {
                int prefabIndex = (int)GetRandomNumber(0, obstaclePrefab.Length);
                Instantiate(obstaclePrefab[prefabIndex], GetRandomSpawnPosition(), obstaclePrefab[prefabIndex].transform.rotation);
            }
        }
    }

    private void SpawnPowerup()
    {
        if (!gameOver)
        {
            int prefabIndex = (int)GetRandomNumber(0, powerupPrefab.Length);
            Instantiate(powerupPrefab[prefabIndex], GetRandomSpawnPosition(), powerupPrefab[prefabIndex].transform.rotation);
            Debug.Log("Powerup Spawned! Type: " + powerupPrefab[prefabIndex].gameObject.name);
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        float newPositionZ;
        int maxAttempts = 10;
        int attempts = 0;

        do
        {
            newPositionZ = Random.Range(horizonSpawnPosition.z - rightLeftSpawnLimit, horizonSpawnPosition.z + rightLeftSpawnLimit);
            attempts++;
        }
        while (IsTooClose(newPositionZ) && attempts < maxAttempts);
        recentSpawnPositionsZ.Add(newPositionZ);

        if (recentSpawnPositionsZ.Count >= 10)
        {
            recentSpawnPositionsZ.RemoveAt(0);
        }
        float newPositionX = Random.Range(horizonSpawnPosition.x - 5f, horizonSpawnPosition.x + 5f);

        return new Vector3(newPositionX, horizonSpawnPosition.y, newPositionZ);
    }

    private bool IsTooClose(float candidateZ)
    {
        foreach (float existingZ in recentSpawnPositionsZ)
        {

            if (Mathf.Abs(candidateZ - existingZ) <= minSeparationZ)
            {
                return true;
            }
        }

        return false;
    }

    private float GetRandomNumber(float lowRange, float topRange)
    {
        return Random.Range(lowRange, topRange);
    }

    public void IncreaseSpeed()
    {
        horizonSpeed *= speedMultiplier;
        modHorizonSpeed *= modSpeedMultiplier;
        horizonSpeed = Mathf.Min(horizonSpeed, maxHorizonSpeed);
    }

    IEnumerator IncreaseScore()
    {
        while (!gameOver && isGameActive)
        {
            yield return new WaitForSeconds(increaseDifficultyTime);
            GetScorePoints(obtainedPointsPerTime);
        }
    }

    public void GetScorePoints(int obtainedPoints)
    {
        score += obtainedPoints * difficulty;
    }

    public void IncreaseObstacleSpawnRate()
    {
        obstacleCurrentSpawnTime -= obstacleSpawnReductionRate;
        obstacleCurrentSpawnTime = Mathf.Max(obstacleSpawnMinTime, obstacleCurrentSpawnTime);
        difficulty++;
    }

    private void UpdateSpeedText(float speed)
    {
        speedText.text = "Speed: " + (int)speed;
        yourSpeedText.text = "Your speed: \n" + (int)speed;
    }

    private void UpdateScoreText(int score)
    {
        scoreText.text = "Score: " + score;
        yourScoreText.text = "Your score: \n" + score;
    }

    private void UpdateFuelBar()
    {
        if (fuelCurrentBar != null)
        {
            float fillAmount = playerLateralScrollScript.GetFuelCurrent() / playerLateralScrollScript.GetFuelMax();
            fuelCurrentBar.rectTransform.localScale = new Vector3(fillAmount, 1f, 1f);
            fuelCurrentBar.color = Color.Lerp(Color.red, Color.green, fillAmount);
        }
    }

    private void UpdateBombIndicator()
    {
        bombIndicator.gameObject.SetActive(playerLateralScrollScript.GetHasBomb());
    }

    private void UpdateUI()
    {
        dodgeObstaclesUIHandlerScript.playerNameText.text = MainManager.Instance.playerName;
        UpdateScoreText(score);
        UpdateSpeedText(horizonSpeed);
        UpdateFuelBar();
        UpdateBombIndicator();
    }

    public void GameOverProcedure()
    {
        Debug.Log("Game Over!");
        isGameActive = false;
        gameOver = true;
        dodgeObstaclesUIHandlerScript.HideUI();
        CancelInvoke(nameof(IncreaseSpeed));
        CancelInvoke(nameof(IncreaseObstacleSpawnRate));
        gameOverScreen.SetActive(true);
        dodgeObstaclesUIHandlerScript.mainMenuButton.SetActive(true);
        audioManagerScript.stopBackgroundMusic();
        SetHighScores();
        MainManager.Instance.SaveScores();
    }

    public void SetHighScores()
    {
        if (score > MainManager.Instance.highScore)
        {
            MainManager.Instance.highScorePlayerName = MainManager.Instance.playerName;
            MainManager.Instance.highScore = score;
            MainManager.Instance.highSpeed = (int)horizonSpeed;
        }        
    }
}
