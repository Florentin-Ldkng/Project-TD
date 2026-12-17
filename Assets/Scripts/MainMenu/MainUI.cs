using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject playtestPopup, mainMenu, levelSelect;
    public bool firstStart = true;
    public MainMenu mainMenuScript;
    public Button PlayButton;
    public TextMeshProUGUI Version;
    private int selectedMode = 0;
    private int selectedLevel = 0;
    private GameObject currPopup;


    public List<Button> LevelSliderButtons;
    public Slider Slider;

    void Start()
    {
        Version.text = $"V{Application.version}";
    }

    // Update is called once per frame
    void Update()
    {
           
    }
    
    public void ClosePopup()
    {
        playtestPopup.SetActive(false);
        currPopup = null;
    }

    public void OpenLevelSelectButton()
    {
        if (firstStart == true)
        {
            playtestPopup.SetActive(true);
            firstStart = false;
            currPopup = playtestPopup;
        }
        else
        {
            mainMenu.SetActive(false);
            levelSelect.SetActive(true);
            UpdateUnlockedLevels(0);
        }

    }

    public void PlayButtonClick()
    {
        mainMenuScript.SceneLoader(selectedMode, selectedLevel);
    }

    public void SelectLevel(int LevelID)
    {
        selectedLevel = LevelID;
        PlayButton.interactable = true;
    }

    public void UpdateUnlockedLevels(int TowerIndex)
    {
        //TODO Make TowerID changable when more turrets are allowed
        int levelID = SettingsController.Instance.save.unlocks[TowerIndex];

        Slider.value = levelID;
        for (int i = 0; i <= levelID; i++)
        {
            LevelSliderButtons[i].interactable = true;
        }

    }
}
