using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int Wave = 0;
    public int MaxWave;
    public int PlayerHP;
    public int Gold;

    public PlayerController _playerController;
    public EnemyController _enemyController;

    public int MapSize = 5;
    public Level CurrentLevel;


    /// <summary>
    /// Events
    /// </summary>
    public event System.Action OnMapCompletion;
    public event System.Action OnGameOver;
    public event System.Action<int> OnGoldChange;
    public event System.Action<int> OnHPChange;
    public event System.Action<int,int> OnWaveChange;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;

        _enemyController.OnEmptyList += WaveCompleted;

        MaxWave = CurrentLevel.Waves.Count - 1;
        PlayerHP = CurrentLevel.PlayerHP;
        Gold = CurrentLevel.Gold;

        _enemyController.Waves = CurrentLevel.Waves;

        OnWaveChange?.Invoke(Wave,MaxWave);
        OnHPChange?.Invoke(PlayerHP);
        OnGoldChange?.Invoke(Gold);

        _enemyController.StartSpawning(Wave);
    }
    private void WaveCompleted()
    {
        if (PlayerHP <= 0)
        {
            return;
        }

        if (Wave < MaxWave)
        {
            Wave++;
            _enemyController.StartSpawning(Wave);

            OnWaveChange?.Invoke(Wave,MaxWave);
        }
        else
        {
            MapComplete();
        }
    }

    public void RemoveGold(int Gold)
    {
        this.Gold -= Gold;
        OnGoldChange?.Invoke(this.Gold);
    }
    public void AddGold(int Gold)
    {
        this.Gold += Gold;
        OnGoldChange?.Invoke(this.Gold);
    }
    private void MapComplete()
    {
        StartCoroutine(MapCompletion(2));
    }

    public void DamagePlayer(Enemy enemyStats)
    {
        PlayerHP -= enemyStats.playerDamage;

        OnHPChange?.Invoke(PlayerHP);

        if (PlayerHP <= 0)
        {
            Time.timeScale = 0;
            OnGameOver?.Invoke();
        }
    }

    private IEnumerator MapCompletion(int sec)
    {
        yield return new WaitForSeconds(sec);
        SettingsController.Instance.FinishLevel(SceneManager.GetActiveScene().name);
        Time.timeScale = 0;
        OnMapCompletion?.Invoke();
    }
}

