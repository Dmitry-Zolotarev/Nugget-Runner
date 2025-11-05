using UnityEngine.SceneManagement;
using UnityEngine;
using System.IO;
using System;
public class MenuComponent : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField]private TMPro.TextMeshProUGUI bestScoreLabel1, bestScoreLabel2;
    [SerializeField] private GameObject mainMenu, gameUI;
    private void Start()
    {
        Time.timeScale = 1;
        int bestScore = LoadBestScore();
        bestScoreLabel1.text = "Best: " + bestScore;
        bestScoreLabel2.text = "Best score: " + bestScore;
        gameUI.SetActive(false);
    }
    private int LoadBestScore()
    {
        string path = Path.Combine(Application.persistentDataPath, "bestScore.txt");
        if (File.Exists(path) && int.TryParse(File.ReadAllText(path), out int score))
        {
            return score;
        }
        else return 0;
    }
    public void StartGame()
    {
        mainMenu.SetActive(false);
        gameUI.SetActive(true);
    }
    public void ExitToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainLevel");
    }
    public void ExitGame() => Application.Quit();
}
