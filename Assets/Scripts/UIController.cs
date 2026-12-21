using NUnit.Framework;
using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI WaveText;
    public TextMeshProUGUI GoldText;
    public TextMeshProUGUI HpText;
    public TextMeshProUGUI XpText;
    public TextMeshProUGUI UpgradeGoldText;
    public TextMeshProUGUI DestroyGoldText;
    public TextMeshProUGUI SpawningSubtext;
    public Slider HealthSlider;
    public Slider XPSlider;
    public GameManager GameManager;
    public EnemyController EnemyController;
    public PlayerController PlayerController;
    public List<TextMeshProUGUI> TowerPrices; //Ordered after Tower id
    public GameObject GameoverEmpty;
    public GameObject GameoverText;
    public GameObject YouWonText;
    public GameObject PauseEmpty;
    public GameObject TowerUpgradeEmpty;
    private Coroutine TowerUpgradeEmptyCoroutine;
    public GameObject TowerPlacementEmpty;
    private Coroutine TowerPlacementEmptyCoroutine;
    public GameObject NormalStateEmpty;
    public GameObject Flag;
    private UiStates currUiState;
    private int currTowerDestructionPrice = 0;
    private TowerGeneric towerGeneric;
    private GameObject Tile;
    public AudioSource uiSound;
    public AudioSource musicSound;
    public List<AudioClip> UiSounds;
    public Button nextLevelButton;
    public Sprite unlockedLevelImage;
    private int Enemies;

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
        EnemyController.OnStartSpawning += StartSpawning;

        currUiState = UiStates.BaseState;

        TowerPrices[0].text = 10.ToString();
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
        EnemyController.OnStartSpawning -= StartSpawning;
    }

    public void Start()
    {
        HealthSlider.maxValue = GameManager.PlayerHP;
    }
    public void StartSpawning(List<EnemyOrder> orders)
    {
        Enemies = 0;
        foreach (EnemyOrder order in orders)
        {
            if (order != null)
            {
                Enemies += order.Enemies.Count;
            }          

        }


        StartCoroutine(SpawningText());
    }
    public void GoldChange(int gold)
    {
        GoldText.text = $"{gold}";
    }
    public void HPChange(int hp)
    {
        HpText.text = $"{Mathf.Max(0, hp)}";
        HealthSlider.value = Mathf.Max(0, hp);
    }

    public void WaveChange(int wave, int maxwave)
    {
        WaveText.text = $"Wave: {wave + 1} / {maxwave + 1}";
    }

    public void QuitButton()
    {
        Time.timeScale = 1.0f;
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
        musicSound.Stop();
        NormalStateEmpty.SetActive(false);
        if (GameManager.PlayerHP > 0)
        {            
            YouWonText.SetActive(true);
            uiSound.PlayOneShot(UiSounds[4]);
        }
        else
        {
            GameoverText.SetActive(true);
            uiSound.PlayOneShot(UiSounds[5]);
        }

        var currSceneID = Convert.ToInt32(SceneManager.GetActiveScene().name);
        var levelID = currSceneID % 5;
        var unlockIndex = (currSceneID - levelID) / 5;
                
        if (SettingsController.Instance.save.unlocks[unlockIndex] > levelID)
        {
            nextLevelButton.interactable = true;
            nextLevelButton.GetComponentsInChildren<Image>()[1].sprite = unlockedLevelImage;
        }

        TowerPlacementEmpty.SetActive(false);
        TowerUpgradeEmpty.SetActive(false);
        GameoverEmpty.SetActive(true);
        PlayerController.InteractionController(true);

        currUiState = UiStates.DeathScreen;
    }

    public void NextLevel()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene((Convert.ToInt32(SceneManager.GetActiveScene().name) + 1).ToString());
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
                if (TowerPlacementEmptyCoroutine is not null)
                { StopCoroutine(TowerPlacementEmptyCoroutine); }
                TowerPlacementEmptyCoroutine = StartCoroutine(MoveUIPart(TowerPlacementEmpty, TowerPlacementEmpty.GetComponent<RectTransform>().anchoredPosition.y, -320, .2f, true, () => TowerPlacementEmpty.SetActive(false)));
                PlayerController.FocusController(false);
                currUiState = UiStates.BaseState;
                break;
            case UiStates.TowerUpgradeMenu:
                if (TowerUpgradeEmptyCoroutine is not null)
                { StopCoroutine(TowerUpgradeEmptyCoroutine); }
                TowerUpgradeEmptyCoroutine = StartCoroutine(MoveUIPart(TowerUpgradeEmpty, TowerUpgradeEmpty.GetComponent<RectTransform>().anchoredPosition.x, 160, .2f, false, () => TowerUpgradeEmpty.SetActive(false)));
                currTowerDestructionPrice = 0;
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
                if (TowerPlacementEmptyCoroutine is not null)
                { StopCoroutine(TowerPlacementEmptyCoroutine); }
                TowerPlacementEmptyCoroutine = StartCoroutine(MoveUIPart(TowerPlacementEmpty, TowerPlacementEmpty.GetComponent<RectTransform>().anchoredPosition.y, -220, .2f, true));
                AdjustTowerPriceColor();
                TowerPlacementEmpty.SetActive(true);
                currUiState = UiStates.TowerBuildMenu;
                break;
            case "Tower":
                if (TowerUpgradeEmptyCoroutine is not null)
                { StopCoroutine(TowerUpgradeEmptyCoroutine); }
                TowerUpgradeEmptyCoroutine = StartCoroutine(MoveUIPart(TowerUpgradeEmpty, TowerUpgradeEmpty.GetComponent<RectTransform>().anchoredPosition.x, 0, .2f, false));
                towerGeneric = tile.GetComponentInParent<TowerGeneric>();
                this.Tile = tile;
                CalculateTowerDestructionPrice();
                RefreshTowerUpgadeUI(towerGeneric.XP, towerGeneric.XPThreshhold);
                UpgradeGoldText.text = $"-{towerGeneric.UpgradeCost}";
                towerGeneric.OnXPGain += RefreshTowerUpgadeUI;
                TowerUpgradeEmpty.SetActive(true);
                currUiState = UiStates.TowerUpgradeMenu;
                break;
            default:
                break;
        }
    }
    public void PlaceTower(int TowerID)
    {
        if (GameManager.Gold >= 10)
        {
            PlayAudio(1);
            PlayerController.PlaceTower();
            EscapeLogic();
        }
        else
        {
            PlayAudio(6);
        }

    }

    private void AdjustTowerPriceColor()
    {
        //TODO Change to use infrastructure of Towers as soon as Base Cost and ID is saved
        foreach (var item in TowerPrices)
        {
            if (GameManager.Gold >= 10)
            {
                item.color = Color.white;
            }
            else
            {
                item.color = Color.red;
            }
        }
    }
    public void LevelUpTower()
    {
        if (GameManager.Gold >= towerGeneric.UpgradeCost && towerGeneric.readyToLevelUp)
        {
            PlayAudio(3);
            GameManager.RemoveGold(towerGeneric.UpgradeCost);
            towerGeneric.LevelUp();
            RefreshTowerUpgadeUI(towerGeneric.XP, towerGeneric.XPThreshhold);
            UpgradeGoldText.text = $"{towerGeneric.UpgradeCost}G";

            CalculateTowerDestructionPrice();
        }
        else
        {
            PlayAudio(6);
        }

    }

    private void CalculateTowerDestructionPrice()
    {
        currTowerDestructionPrice = 0;
        for (int i = 0; i < towerGeneric.CurrentLevel; i++)
        {
            currTowerDestructionPrice += towerGeneric.TowerBaseStats[i].UpgradeCost;
        }
        currTowerDestructionPrice += 10;
        DestroyGoldText.text = $"+{currTowerDestructionPrice}";
    }
    public void DestroyTower()
    {
        GameManager.AddGold(currTowerDestructionPrice);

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
        XpText.text = $"{XP} / {XPThreshold} XP";
        XPSlider.maxValue = XPThreshold;
        XPSlider.value = XP;
    }

    private IEnumerator SpawningText()
    {
        SpawningSubtext.text = $"Spawning {Enemies} Enemies";

        Flag.SetActive(true);
        yield return new WaitForSeconds(.5f);

        yield return MoveUIPart(Flag, 220, 149, .5f, true);

        yield return new WaitForSeconds(5f);

        yield return MoveUIPart(Flag, 149, 220, .5f, true, () => Flag.SetActive(false));
    }

    private IEnumerator MoveUIPart(GameObject objToMove, float startVal, float endVal, float duration, bool Vertical, System.Action OnFinishedMoving = null)
    {
        var rt = (RectTransform)objToMove.transform;

        float x = rt.anchoredPosition.x;
        float y = rt.anchoredPosition.y;

        float temp = 0f;
        for (float time = 0f; time < duration; time += Time.unscaledDeltaTime)
        {
            temp = Mathf.Lerp(startVal, endVal, time / duration);
            if (Vertical)
            {
                y = temp;
            }
            else
            {
                x = temp;
            }

            rt.anchoredPosition = new Vector2(x, y);
            yield return null;
        }

        rt.anchoredPosition = new Vector2(x, y);

        OnFinishedMoving?.Invoke();
    }

    public void PlayAudio(int index)
    {
        uiSound.clip = UiSounds[index];
        uiSound.Play();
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
