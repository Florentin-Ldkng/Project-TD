using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public TextMeshProUGUI text;
    public void LoadLevel1()
    {
        SceneManager.LoadScene(1);
    }

    public void CloseGame()
    {
        Application.Quit();
    }

    public void Email()
    {
        GUIUtility.systemCopyBuffer = "jobsearch@ldkng.dev";
        text.text = "Copied to clipboard";
        StartCoroutine(EmailReturn());
    }


    private IEnumerator EmailReturn()
    {
        yield return new WaitForSeconds(5);
        text.text = "jobsearch@ldkng.dev";
    }
}
