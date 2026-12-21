using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class SettingsController : MonoBehaviour
{
    public static SettingsController Instance { get; private set; }
    public Settings settings;
    public Save save;
    public AudioMixer audioMixer;
    public List<Mesh> Lods;
    public List<MeshFilter> Grasses;
    private void Awake()
    {
        if (Instance != null)
        {
            { Destroy(gameObject); return; }
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        SceneManager.sceneLoaded += OnSceneLoad;
        LoadPersistent();
        SetLoadedValues(); 
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoad;
    }

    private void LoadPersistent()
    {        
        save = FileController.GTDReadFile<Save>();
        settings = FileController.GTDReadFile<Settings>();
    }

    public void UpdateSaveFile()
    {
        FileController.GTDWriteFile(save);
    }
    public void WriteConfig()
    {
        FileController.GTDWriteFile(settings);
    }
    public void SetLoadedValues()
    {
        setAudio("Master",settings.VolumeMaster);
        setAudio("Music", settings.VolumeMusic);
        setAudio("SFX", settings.VolumeSFX);
        setAudio("UI SFX", settings.VolumeUISFX);
        setAudio("Ambience", settings.VolumeAmbiance);

        SetGrassDetail(settings.GrassLod);
    }

    public void FinishLevel(string sceneName)
    {
        var campaignID = Convert.ToInt32(sceneName);
        var levelID = campaignID % 5;

        if (levelID < 4 && save.unlocks[(campaignID - levelID)/5] < levelID + 1)
        {
            save.unlocks[(campaignID - levelID) / 5] = levelID + 1;
            UpdateSaveFile();
        }
        
    }
    public void SetGrassDetail(int Lod)
    {
        foreach (var g in Grasses)
        {
            g.sharedMesh = Lods[Lod];
        }

        settings.GrassLod = Lod;
    }
    public void SetGrassDensity(float Density)
    {
        settings.GrassDensity = Density;
    }
    public void setAudio(string name,float value)
    {
        audioMixer.SetFloat(name, value);

        switch (name)
        {
            case "Master":
                settings.VolumeMaster = value;
                break;
            case "Music":
                settings.VolumeMusic = value;
                break;
            case "SFX":
                settings.VolumeSFX = value;
                break;
            case "UI SFX":
                settings.VolumeUISFX = value;
                break;
            case "Ambience":
                settings.VolumeAmbiance = value;
                break;
            default:
                break;
        }
    }

    private void OnSceneLoad(Scene scene, LoadSceneMode mode)
    {
        var terrain = GameObject.Find("Terrain")?.GetComponent<Terrain>();

        if (terrain != null)
        {
            terrain.detailObjectDensity = settings.GrassDensity;
        }
    }

}


