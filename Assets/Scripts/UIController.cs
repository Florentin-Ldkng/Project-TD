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
    
    void Awake()
    {
        GameManager.OnHPChange += HPChange;
        GameManager.OnWaveChange += WaveChange;
        GameManager.OnGoldChange += GoldChange;
    }

    private void OnDisable()
    {
        GameManager.OnHPChange -= HPChange;
        GameManager.OnWaveChange -= WaveChange;
        GameManager.OnGoldChange -= GoldChange;
    }

    public void GoldChange(int gold)
    {
        GoldText.text = $"Gold: {gold}";
    }
    public void HPChange(int hp)
    {
        
        HpText.text = $"Hp: {hp}";

        if (hp <= 0)
        {
            GameOver();
        }
    }

    public void WaveChange(int wave,int maxwave)
    {
        WaveText.text = $"Wave: {wave + 1} / {maxwave + 1}";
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
