using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI WaveText;
    public TextMeshProUGUI GoldText;
    public TextMeshProUGUI HpText;
    public GameManager GameManager;
    public PlayerController PlayerController;
    public GameObject GameoverEmpty;
    private UiStates currUiState;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void OnEnable()
    {
        GameManager.OnHPChange += HPChange;
        GameManager.OnWaveChange += WaveChange;
        GameManager.OnGoldChange += GoldChange;
        GameManager.OnGameOver += GameOver;

        currUiState = UiStates.BaseState;
    }

    private void OnDisable()
    {
        GameManager.OnHPChange -= HPChange;
        GameManager.OnWaveChange -= WaveChange;
        GameManager.OnGoldChange -= GoldChange;
        GameManager.OnGameOver -= GameOver;
    }

    public void GoldChange(int gold)
    {
        GoldText.text = $"Gold: {gold}";
    }
    public void HPChange(int hp)
    {        
        HpText.text = $"Hp: {Mathf.Max(0,hp)}";
    }

    public void WaveChange(int wave,int maxwave)
    {
        WaveText.text = $"Wave: {wave + 1} / {maxwave + 1}";
    }

    public void QuitButton()
    {
        Application.Quit();
    }

    public void RetryButton()
    {
        Time.timeScale = 1.0f;
        var SceneBuffer = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(SceneBuffer);
        
    }

    public void GameOver()
    {
        GameoverEmpty.SetActive(true);
        currUiState = UiStates.DeathScreen;
    }
}

enum UiStates
{
    DeathScreen,
    PauseMenu,
    TowerBuildMenu,
    TowerUpgradeMenu,
    BaseState
}
