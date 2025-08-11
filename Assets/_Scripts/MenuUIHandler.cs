using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuUIHandler : MonoBehaviour
{
[SerializeField] private TextMeshProUGUI highScorePlayerText;
[SerializeField] private TextMeshProUGUI highSpeedText;
[SerializeField] private TextMeshProUGUI highScoreText;
[SerializeField] private TMP_InputField playerNameField;
[SerializeField] private GameObject enterNameText;


    void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        if (MainManager.Instance.playerName != "") {
            playerNameField.text = MainManager.Instance.playerName;
        }
        highScorePlayerText.text = "High Score player:\n" + MainManager.Instance.highScorePlayerName;
        highSpeedText.text = "High Speed: " + MainManager.Instance.highSpeed;
        highScoreText.text = "High Score: " + MainManager.Instance.highScore;
    }

    public void SetPlayerName()
    {
        MainManager.Instance.playerName = playerNameField.text;
    }

    public void LoadGame()
    {
        if (MainManager.Instance.playerName == "")
        {
            enterNameText.SetActive(true);
            return;            
        }
        SceneManager.LoadScene(1);
        
    }

    public void Exit()
    {

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
