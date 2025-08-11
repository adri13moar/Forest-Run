using System.IO;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    public static MainManager Instance;
    public string playerName;
    public string highScorePlayerName;    
    public int highScore;
    public int highSpeed;
    private string savefileName = "/savefile.json";

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        LoadScores();
        DontDestroyOnLoad(gameObject);
    }

    [System.Serializable]
    class SaveData
    {
        public string playerName;
        public int maxScore;
        public int maxSpeed;
    }

    public void SaveScores()
    {
        SaveData data = new SaveData();
        data.playerName = highScorePlayerName;
        data.maxScore = highScore;
        data.maxSpeed = highSpeed;
        string json = JsonUtility.ToJson(data);
        File.WriteAllText(Application.persistentDataPath + savefileName, json);
    }

    public void LoadScores()
    {
        string path = Application.persistentDataPath + savefileName;
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            highScorePlayerName = data.playerName;
            highScore = data.maxScore;
            highSpeed = data.maxSpeed;
        }
    }

}
