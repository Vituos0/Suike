using System.Collections;
using System.Collections.Generic;
using System.Net.Http.Headers;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private TextMeshProUGUI gameScoreText;
    [SerializeField] private TextMeshProUGUI MenuGameHighScoreText;

    [Header("Settings")]
    [SerializeField] private float multiplier;
    private int score;
    private int highscore;

    [Header("Data")]
    private const string HighscoreKey = "Highscore";
    private void Awake()
    {
        LoadData();
        MergeManager.onMergeProcess += MergeProcessCallback;

        GameManager.onGameStateChanged += GameStateChangedCallback;
    }
    private void OnDestroy()
    {
        MergeManager.onMergeProcess -= MergeProcessCallback;
        GameManager.onGameStateChanged -= GameStateChangedCallback;
        
    }
    // Start is called before the first frame update
    void Start()
    {
        UpdateScore();
        UpdateHighscore();
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void MergeProcessCallback(FruitType fruitType, Vector2 nothing)
    {
        int scoreAmount = (int)fruitType;
        score += (int)(scoreAmount * multiplier);

        UpdateScore();
    }
    private void UpdateScore()
    {
        gameScoreText.text = score.ToString();
    }
    
    private void UpdateHighscore()
    {
        MenuGameHighScoreText.text = highscore.ToString();
    }
    private void GameStateChangedCallback(GameState gameState)
    {
        switch (gameState)
        {
            case GameState.Gameover:
                CompareHighScore();
                break;
        }
    }
    private void CompareHighScore()
    {
        if (score > highscore)
        {
            highscore = score;
            SaveData();
        }
    }
    private void SaveData()
    {
        PlayerPrefs.SetInt(HighscoreKey,highscore); // Ghi điểm cao vào PlayerPref
    }

    private void LoadData()
    {
        highscore = PlayerPrefs.GetInt(HighscoreKey); //Đọc dữ liệu từ PlayerPref
    }
}
