using NUnit.Framework;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SettingsController : MonoBehaviour
{
    public static SettingsController Instance { get; private set; }
    public Settings settings;
    public Save save;


    public Mesh Lod0, Lod1, Lod2;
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
    }    

    private void LoadPersistent()
    {        
        save = FileController.GTDReadFile<Save>();

    }

    public void UpdateSaveFile()
    {
        FileController.GTDWriteFile(save);
    }

}


