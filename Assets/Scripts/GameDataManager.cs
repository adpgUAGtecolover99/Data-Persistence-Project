using System.IO;
using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }

    
    public string PlayerName = "Player";


    public string BestPlayerName { get; private set; } = "-";
    public int BestScore { get; private set; }

    private string SavePath => Application.persistentDataPath + "/highscore.json";

    
    [System.Serializable]
    class SaveData
    {
        public string bestPlayerName;
        public int bestScore;
    }

    private void Awake()
    {

        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

   
        LoadHighScore();
    }

    public bool TrySetHighScore(int score)
    {
        if (score <= BestScore)
        {
            return false;
        }

        BestScore = score;
        BestPlayerName = PlayerName;
        SaveHighScore();
        return true;
    }

    public string GetBestScoreText()
    {
        return $"Best Score : {BestPlayerName} : {BestScore}";
    }

    public void SaveHighScore()
    {
        SaveData data = new SaveData();
        data.bestPlayerName = BestPlayerName;
        data.bestScore = BestScore;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(SavePath, json);
    }

    public void LoadHighScore()
    {
        if (File.Exists(SavePath))
        {
            string json = File.ReadAllText(SavePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            BestPlayerName = data.bestPlayerName;
            BestScore = data.bestScore;
        }
    }
}