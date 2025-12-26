using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class UIManager : MonoBehaviour
{
    [Header("Elements")]
    [SerializeField] private GameObject menuPanel;   
    [SerializeField] private GameObject gamePanel;   
    [SerializeField] private GameObject gameoverPanel;
    [SerializeField] private GameObject settingPanel;

    private void Awake()
    {
        GameManager.onGameStateChanged += GameStateChangeCallback;
    }
    // Start is called before the first frame update
    void Start()
    {
        //SetMenu();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnDestroy()
    {
        GameManager.onGameStateChanged -= GameStateChangeCallback;
    }
    private void GameStateChangeCallback(GameState gameState)
    {
        switch(gameState)
        {
            case GameState.Menu:
                SetMenu();
                break;

            case GameState.Game:
                SetGame();
                break;

            case GameState.Gameover:
                SetGameOver();
                break;
        }    
    }
    private void SetMenu()
    {
        menuPanel.SetActive(true);
        gamePanel.SetActive(false);
        gameoverPanel.SetActive(false);
        settingPanel.SetActive(false);
    }
    
    private void SetGame()
    {
        gamePanel.SetActive(true);
        menuPanel.SetActive(false);
        gameoverPanel.SetActive(false);
    }
    private void SetGameover()
    {
        gameoverPanel.SetActive(true);
        menuPanel.SetActive(false);
        gamePanel.SetActive(false);
    }
    public void PlayButtonCallback()
    {
        GameManager.instance.SetGameState();
        SetGame();
    }
    public void SetGameOver()
    {
        SetGameover();
    }
    public void NextButtonCallback()
    {
        GameManager.instance.ReloadLevel();
    }

    public void SettingsButtonCallback()
    {
        settingPanel.SetActive(true);
    }
    public void CloseSettingsPanel()
    {
        settingPanel.SetActive(false);
    }
}
