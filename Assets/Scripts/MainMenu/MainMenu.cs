using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public void Awake()
    {
    }

    public void OnDisable()
    {
    }
    public void SceneLoader(int ModeSelect, int LevelSelect)
    {
        int mSelect = ModeSelect;
        int lSelect = LevelSelect;

        string SceneID = $"{(ModeSelect * 5) + lSelect}";

        SceneManager.LoadScene(SceneID);
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void FinishedLoading()
    {
    }
    
}
