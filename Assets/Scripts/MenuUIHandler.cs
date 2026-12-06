using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class MenuUIHandler : MonoBehaviour
{
    public TMP_InputField NameInputField;
    public TMP_Text BestScoreText;

    private void Start()
    {
        
        if (GameDataManager.Instance != null && BestScoreText != null)
        {
            BestScoreText.text = GameDataManager.Instance.GetBestScoreText();
        }
    }

    public void StartNew()
    {
        
        if (GameDataManager.Instance != null)
        {
            string enteredName = NameInputField.text.Trim();
            GameDataManager.Instance.PlayerName = string.IsNullOrEmpty(enteredName) ? "Player" : enteredName;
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