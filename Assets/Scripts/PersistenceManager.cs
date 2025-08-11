using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;

#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PersistenceManager : MonoBehaviour
{
    public static PersistenceManager Instance;
    public string playerName;
    public int maxScore;
    public Text nameAndScoreText;
    public InputField nameField;

    private string topPlayerName;
    private int topScore;

    // Start is called before the first frame update
    private void Start()
    {
        if (nameField != null)
        {
            nameField.onValueChanged.AddListener(setPlayerName);

            if (!string.IsNullOrEmpty(topPlayerName))
            {
                nameField.SetTextWithoutNotify(topPlayerName);
                playerName = topPlayerName;
            }
        }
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

        topPlayerName = "";
        topScore = 0;
        loadTopScore();
        updateScoreText(topPlayerName, topScore);
    }

    public void StartNew()
    {
        SceneManager.LoadScene(1);
    }

    public void updateScoreText(string name, int score)
    {
        nameAndScoreText.text = "Best Score: " + name + " : " + score;
    }

    public void Quit()
    {

        #if UNITY_EDITOR
                EditorApplication.ExitPlaymode();
        #else
                        Application.Quit(); // original code to quit Unity player
        #endif
    }

    public void setPlayerName(string playerName)
    {
        Instance.playerName = playerName;
    }

    [System.Serializable]
    class TopScore
    {
        public string topPlayerName;
        public int topScore;
    }

    public void loadTopScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            TopScore data = JsonUtility.FromJson<TopScore>(json);

            topPlayerName = data.topPlayerName;
            topScore = data.topScore;
        }
    }

    public void setUser()
    {
        if (topPlayerName != "")
        {
            nameField.SetTextWithoutNotify(topPlayerName);
        }
        
    }

}
