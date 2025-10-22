using UnityEngine.SceneManagement;
using UnityEngine;
using System.IO;
using System;
public class StartGame : MonoBehaviour
{
    // Start is called before the first frame update
    public TMPro.TextMeshProUGUI bestScoreLabel;
    
    private void Start()
    {
        Time.timeScale = 1;
        try {
            bestScoreLabel.text = "Best score: " + float.Parse(File.ReadAllText(Application.persistentDataPath + "bestScore.txt"));
        }
        catch (Exception) { }    
    }
    public void startGame()
    {
        SceneManager.LoadScene(1);
    }
}
