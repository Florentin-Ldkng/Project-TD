using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainUI : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject playtestPopup, mainMenu, levelSelect, SettingsMenu;
    public MainMenu mainMenuScript;
    public Button PlayButton;
    public TextMeshProUGUI Version;
    private int selectedMode = 0;
    private int selectedLevel = 0;
    private GameObject currPopup;
    public List<Slider> VolumeSliders;
    public List<Button> LevelSliderButtons;
    public List<TextMeshProUGUI> GrassLodButtons;
    public TextMeshProUGUI LastGrassLodButton;
    public Color GrassLodColor;
    public GameObject GrassLodLine;
    public Slider Slider;
    public Slider GrassDensitySlider;
    public AudioClip ButtonSound;
    public AudioSource ButtonSource;

    public Sprite SelectedLevelSprite, DeselectedLevelSprite;
    public Button lastLevelSelectButton;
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
        ButtonSource.PlayOneShot(ButtonSound);
        playtestPopup.SetActive(false);
        currPopup = null;
        OpenLevelSelectButton();
    }

    public void OpenLevelSelectButton()
    {
        ButtonSource.PlayOneShot(ButtonSound);
        if (SettingsController.Instance.save.firstStart == true)
        {
            playtestPopup.SetActive(true);
            SettingsController.Instance.save.firstStart = false;
            currPopup = playtestPopup;
            SettingsController.Instance.UpdateSaveFile();
        }
        else
        {
            mainMenu.SetActive(false);
            levelSelect.SetActive(true);
            UpdateUnlockedLevels(0);
        }

    }

    public void SettingsMenuOpen()
    {
        ButtonSource.PlayOneShot(ButtonSound);
        UpdateSettingsMenu();
        mainMenu.SetActive(false);
        SettingsMenu.SetActive(true);
    }
    public void PlayButtonClick()
    {
        ButtonSource.PlayOneShot(ButtonSound);
        mainMenuScript.SceneLoader(selectedMode, selectedLevel);
    }

    public void SelectLevel(int LevelID)
    {
        ButtonSource.PlayOneShot(ButtonSound);        
        selectedLevel = LevelID;
        if (LevelSliderButtons[LevelID] != lastLevelSelectButton)
        {
            LevelSliderButtons[LevelID].gameObject.GetComponent<Image>().sprite = SelectedLevelSprite;
            lastLevelSelectButton.gameObject.GetComponent<Image>().sprite = DeselectedLevelSprite;
            lastLevelSelectButton = LevelSliderButtons[LevelID];
        }
        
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

        LevelSliderButtons[levelID].gameObject.GetComponent<Image>().sprite = SelectedLevelSprite;
        lastLevelSelectButton = LevelSliderButtons[levelID];
        selectedLevel = levelID;
        PlayButton.interactable = true;
    }
    public void UpdateSettingsMenu()
    {
        VolumeSliders[0].value = SettingsController.Instance.settings.VolumeMaster;
        VolumeSliders[1].value = SettingsController.Instance.settings.VolumeMusic;
        VolumeSliders[2].value = SettingsController.Instance.settings.VolumeSFX;

        GrassDensitySlider.value = SettingsController.Instance.settings.GrassDensity;

        GrassDetailButtonLogic(SettingsController.Instance.settings.GrassLod);
    }

    public void GrassDetail(int id)
    {
        ButtonSource.PlayOneShot(ButtonSound);
        GrassDetailButtonLogic(id);
        SettingsController.Instance.SetGrassDetail(id);
    }
    public void GrassDensitySliderValueChange()
    {
        SettingsController.Instance.SetGrassDensity(GrassDensitySlider.value);
    }
    private void GrassDetailButtonLogic(int selectedID)
    {
        if(GrassLodButtons[selectedID] != LastGrassLodButton && LastGrassLodButton != null)
        {
            LastGrassLodButton.color = GrassLodColor;
        }
        GrassLodButtons[selectedID].color = Color.white;
        GrassLodLine.transform.position = new Vector3(GrassLodButtons[selectedID].transform.position.x,GrassLodLine.transform.position.y, GrassLodLine.transform.position.z) ;

        LastGrassLodButton = GrassLodButtons[selectedID];
    }

    public void ReturnButton(int Index)
    {
        ButtonSource.PlayOneShot(ButtonSound);
        switch (Index)
        {
            case 0:
                levelSelect.SetActive(false);
                mainMenu.SetActive(true);
                PlayButton.interactable = false;
                selectedLevel = 0;
                break;
            case 1:
                SettingsMenu.SetActive(false);
                mainMenu.SetActive(true);
                SettingsController.Instance.WriteConfig();
                break;
            default:
                Debug.LogFormat("Unknown Index on ReturnButton");
                break;
        }
    }
    public void AudioSlider(int id)
    {
        float value = VolumeSliders[id].value;

        string[] v = id switch
        {
            0 => new[]{ "Master" },
            1 => new[]{ "Music" },
            _ => new[]{ "SFX", "UI SFX", "Ambience" }
        };

        foreach (string s in v)
        {
            SettingsController.Instance.setAudio(s,value);
        }
    }
}
