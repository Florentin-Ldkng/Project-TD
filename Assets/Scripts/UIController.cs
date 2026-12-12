using Steamworks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI WaveText;
    public TextMeshProUGUI GoldText;
    public TextMeshProUGUI HpText;
    public TextMeshProUGUI XpText;
    public TextMeshProUGUI UpgradeGoldText;
    public TextMeshProUGUI GameoverText;
    public GameManager GameManager;
    public PlayerController PlayerController;
    public GameObject GameoverEmpty;
    public GameObject PauseEmpty;
    public GameObject TowerUpgradeEmpty;
    public GameObject TowerPlacementEmpty;
    private UiStates currUiState;

    private TowerGeneric towerGeneric;
    private GameObject Tile;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    void OnEnable()
    {
        GameManager.OnHPChange += HPChange;
        GameManager.OnWaveChange += WaveChange;
        GameManager.OnGoldChange += GoldChange;
        GameManager.OnGameOver += GameOver;
        GameManager.OnMapCompletion += GameOver;
        PlayerController.EscPress += EscapeLogic;
        PlayerController.OnTileFocused += TowerMenus;

        currUiState = UiStates.BaseState;
    }

    private void OnDisable()
    {
        GameManager.OnHPChange -= HPChange;
        GameManager.OnWaveChange -= WaveChange;
        GameManager.OnGoldChange -= GoldChange;
        GameManager.OnGameOver -= GameOver;
        GameManager.OnMapCompletion -= GameOver;
        PlayerController.EscPress -= EscapeLogic;
        PlayerController.OnTileFocused -= TowerMenus;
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
        SceneManager.LoadScene(0);
    }

    public void RetryButton()
    {
        Time.timeScale = 1.0f;
        var SceneBuffer = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(SceneBuffer);
        
    }

    public void GameOver()
    {
        if (GameManager.PlayerHP > 0)
        {
            GameoverText.text = "You Won";
        }
        else
        {
            GameoverText.text = "Game Over";
        }
        TowerPlacementEmpty.SetActive(false);
        TowerUpgradeEmpty.SetActive(false);
        GameoverEmpty.SetActive(true);
        PlayerController.InteractionController(true);

        currUiState = UiStates.DeathScreen;
    }

    public void EscapeLogic()
    {
        switch (currUiState)
        {
            case UiStates.DeathScreen:
                QuitButton();
                break;
            case UiStates.PauseMenu:
                PauseEmpty.SetActive(false);
                PlayerController.InteractionController(false);
                Time.timeScale = 1f;
                currUiState = UiStates.BaseState;
                break;
            case UiStates.TowerBuildMenu:
                TowerPlacementEmpty.SetActive(false);
                PlayerController.FocusController(false);
                currUiState = UiStates.BaseState;
                break;
            case UiStates.TowerUpgradeMenu:
                TowerUpgradeEmpty.SetActive(false);
                PlayerController.FocusController(false);
                towerGeneric.OnXPGain -= RefreshTowerUpgadeUI;
                towerGeneric = null;
                Tile = null;
                currUiState = UiStates.BaseState;
                break;
            case UiStates.BaseState:
                Time.timeScale = 0f;
                PlayerController.InteractionController(true);
                PauseEmpty.SetActive(true);
                currUiState = UiStates.PauseMenu;
                break;
            default:
                Debug.LogError("Ui in Unknown State at Esc Press");
                break;
        }
    }

    public void TowerMenus(string tileType, GameObject tile)
    {
        switch (tileType)
        {
            case "Placeable":
                TowerPlacementEmpty.SetActive(true);
                currUiState = UiStates.TowerBuildMenu;
                break;
            case "Tower":
                towerGeneric = tile.GetComponentInParent<TowerGeneric>();
                this.Tile = tile;
                RefreshTowerUpgadeUI(towerGeneric.XP, towerGeneric.XPThreshhold);
                UpgradeGoldText.text = $"{towerGeneric.UpgradeCost}G";
                towerGeneric.OnXPGain += RefreshTowerUpgadeUI;
                TowerUpgradeEmpty.SetActive(true);
                currUiState = UiStates.TowerUpgradeMenu;
                break;
            default:
                break;
        }
    }
    public void PlaceTower()
    {
        if (GameManager.Gold >= 10)
        {
            PlayerController.PlaceTower();
            EscapeLogic();
        }
        
    }

    public void LevelUpTower()
    {
        if (GameManager.Gold >= towerGeneric.UpgradeCost && towerGeneric.readyToLevelUp)
        {
            GameManager.RemoveGold(5);
            towerGeneric.LevelUp();
            RefreshTowerUpgadeUI(towerGeneric.XP, towerGeneric.XPThreshhold);
            UpgradeGoldText.text = $"{towerGeneric.UpgradeCost}G";
        }
    }

    public void DestroyTower()
    {
        for (int i = 0; i < towerGeneric.CurrentLevel; i++)
        {
            GameManager.AddGold(towerGeneric.TowerBaseStats[i].UpgradeCost);
        }
        GameManager.AddGold(10);

        PlayerController.DeleteTower();

        EscapeLogic();
    }
    private void RefreshTowerUpgadeUI(int XP, int XPThreshold)
    {
        if (XP >= XPThreshold)
        {
            XpText.color = Color.green;
        }
        else
        {
            XpText.color = Color.white;
        }
        XpText.text = $"{XP} / {XPThreshold}";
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
