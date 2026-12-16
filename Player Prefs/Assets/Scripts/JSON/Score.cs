using UnityEngine;
using TMPro;

public class Score : MonoBehaviour
{
    private int currentScore;

    [SerializeField] private TextMeshProUGUI scoreText;

    public int CurrentScore
    {
        get => currentScore;
        set
        {
            currentScore = Mathf.Max(0, value);
            UpdateUI();
        }
    }

    void Awake()
    {
        UpdateUI();
    }

    public void Add(int amount)
    {
        CurrentScore += amount;
    }

    private void UpdateUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score = " + currentScore;
        }
    }
}
