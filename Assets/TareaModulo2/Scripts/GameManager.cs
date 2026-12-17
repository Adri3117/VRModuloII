using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Referencias")]
    public TextMeshProUGUI scoreText;

    public int Score { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UpdateUI();
    }

    public void AddPoints(int points)
    {
        Score += points;
        UpdateUI();
    }

    public void ResetScore()
    {
        Score = 0;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (scoreText) scoreText.text = "Puntos: " + Score;
    }
}