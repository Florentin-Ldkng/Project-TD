using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI WaveText;
    public TextMeshProUGUI GoldText;
    public TextMeshProUGUI HpText;
    public GameManager GameManager;

    public GameObject GameoverEmpty;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ChangeBasicsState();
    }

    public void ChangeBasicsState()
    {
        WaveText.text = $"Wave: {GameManager.Wave + 1} / {GameManager.MaxWave + 1}";
        GoldText.text = $"Gold: {GameManager.Gold}";
        HpText.text = $"Hp: {GameManager.PlayerHP}";
    }

    public void QuitButton()
    {
        Application.Quit();
    }

    public void RetryButton()
    {
        var mrpenis = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(mrpenis);
        Time.timeScale = 1.0f;
    }

    public void GameOver()
    {
        GameoverEmpty.SetActive(true);
    }
}
