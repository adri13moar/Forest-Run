using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartButton : MonoBehaviour
{
    private Button startButton;
    private GameManager gameManager;
    [SerializeField] private TextMeshProUGUI gameTitleText;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();

        startButton = GetComponent<Button>();
        startButton.onClick.AddListener(StartGame);
    }

    void StartGame()
    {
        gameManager.StartGame();
        gameTitleText.gameObject.SetActive(false);
        gameObject.SetActive(false);
    }
}
