using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering.Universal;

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
        //settings = FileController.GTDReadFile<Settings>();
        LoadPersistent();
        SetLoadedValues();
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

    public void SetLoadedValues()
    {
        setAudio("Master",settings.VolumeMaster);
        setAudio("Music", settings.VolumeMusic);
        setAudio("SFX", settings.VolumeSFX);
        setAudio("UI SFX", settings.VolumeUISFX);
        setAudio("Ambiance", settings.VolumeAmbiance);

        SetGrassDetail(settings.GrassLod);
    }

    public void SetGrassDetail(int Lod)
    {
        foreach (var g in Grasses)
        {
            g.mesh = Lods[Lod];
        }
    }

    public void setAudio(string name,float value)
    {
        audioMixer.SetFloat(name, value);        
    }

}


