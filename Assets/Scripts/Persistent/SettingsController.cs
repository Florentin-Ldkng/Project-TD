using System.IO;
using UnityEngine;

public class SettingsController : MonoBehaviour
{
    Settings settings;
    private void Awake()
    {
        settings = new Settings();
        settings.ResolutionX = Screen.width;
        settings.ResolutionY = Screen.height;
                

        //FileController.GTDWriteFile(settings);

        var a = FileController.GTDReadFile<Settings>();
        
        Debug.Log(a.ResolutionX);
        Debug.Log(a.ResolutionY);

    }    
}


