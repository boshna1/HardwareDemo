using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class Scoring : MonoBehaviour
{
    [SerializeField] Text scoreText;
    [SerializeField] Text streakText;
    [SerializeField] GameObject panel;
    int score;
    int streak;
    public int strike;

    void Update()
    {
        if (strike >= 10)
        {
            panel.SetActive(true);
        }
    }

    public void AddScore(int score)
    {
        this.score += score;
        UpdateUI();
    }

    public void AddStreak(int add)
    {
        streak += add;
        UpdateUI();
    }

    public void ResetStreak()
    {
        streak = 0;
        UpdateUI();
    }

    public void UpdateUI()
    {
        scoreText.text = "Score: " + score.ToString();
        streakText.text = "Note Streak: " + streak.ToString();
    }
}
