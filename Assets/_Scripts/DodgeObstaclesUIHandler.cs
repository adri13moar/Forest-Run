using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DodgeObstaclesUIHandler : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField] private GameObject gameUI;
    [SerializeField] public GameObject gameTitleScreen;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private TextMeshProUGUI gameTitleText;
    [SerializeField] private GameObject starGameButton;
    [SerializeField] public GameObject mainMenuButton;
    [SerializeField] public TextMeshProUGUI playerNameText;
    [SerializeField] public TextMeshProUGUI speedText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI gameOverText;
    [SerializeField] private TextMeshProUGUI yourScoreText;
    [SerializeField] private TextMeshProUGUI yourSpeedText;
    private TextMeshProUGUI playerName;
    private TextMeshProUGUI highScorePlayerName;
    private TextMeshProUGUI maxScore;
    private TextMeshProUGUI maxSpeed;
    private TextMeshProUGUI score;
    private TextMeshProUGUI speed;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    public void StartGame()
    {
        gameManager.StartGame();
        gameTitleText.gameObject.SetActive(false);
        starGameButton.SetActive(false);
        mainMenuButton.SetActive(false);
        ShowUI();
    }

    public void ShowUI()
    {
        gameUI.SetActive(true);
    }

    public void HideUI()
    {
        gameUI.SetActive(false);
    }

    public void LoadMainMenu()
    {
        SceneManager.LoadScene(0);
    }
}
