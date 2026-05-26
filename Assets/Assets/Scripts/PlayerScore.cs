using UnityEngine;
using TMPro;

public class PlayerScore : MonoBehaviour
{
    public TextMeshPro scoreText;
    public int score = 0;

    void Start()
    {
        UpdateScoreText();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    void UpdateScoreText()
    {
        scoreText.text = "Score: " + score;
    }
}