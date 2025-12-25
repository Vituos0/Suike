using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEditor.Search;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Settings")]
    private GameState gameState;

    [Header("Actions")]
    public static Action<GameState> onGameStateChanged;


    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }
    // Start is called before the first frame update
    void Start()
    {
        SetMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    //------------STATE----------
    private void SetMenu()
    {
        SetGameState(GameState.Menu);

    }

    private void SetGame()
    {
        SetGameState(GameState.Game);
    }

    private void SetGameover()
    {
        SetGameState(GameState.Gameover);

    }
//-------------------SET GAME STATE---------------------
    public GameState GetGameState()
    {
        return gameState;
    }
    private void SetGameState(GameState gameState)
    {
        this.gameState = gameState;
        onGameStateChanged?.Invoke(gameState);
    }
    public void SetGameState()
    {
        SetGame();
    }
    public bool IsGameState()
    {
        return gameState == GameState.Game; // Kiểm tra xem hiện tại đã là Game State chưa
 
    }

//---------------------SET GAME OVER STATE---------------
    public void SetGameoverState()
    {
        SetGameover();
    }
    public void ReloadLevel()
    {
        SceneManager.LoadScene(0);
    }
}
