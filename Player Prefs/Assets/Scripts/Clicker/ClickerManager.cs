using TMPro;
using UnityEngine;

public class ClickerManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI highscoreText;

    private int score = 0;

    private void Start()
    {
        highscoreText.text = "Highscore: " + PlayerPrefs.GetInt("Highscore", 0);
        UpdateScoreText();
    }

    public void Click()
    {
        score++;
        UpdateScoreText();
    }

    public void EndGame()
    {
        int highscore = PlayerPrefs.GetInt("Highscore", 0);
        if (score > highscore)
        {
            PlayerPrefs.SetInt("Highscore", score);
            PlayerPrefs.Save();
            highscoreText.text = "Highscore: " + score;
        }
        score = 0;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}
