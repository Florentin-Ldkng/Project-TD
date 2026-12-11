using UnityEngine;
using UnityEngine.Pool;

public class TowerGeneric : MonoBehaviour
{
    public event System.Action OnLevelUp;
    public Tower[] TowerBaseStats = new Tower[5];
    public GameObject[] TowerLevels = new GameObject[5];
    public int CurrentLevel = 0;
    public int XP = 0;
    public int XPThreshhold;
    public int UpgradeCost;
    public ParticleSystem Levelup;
    public ParticleSystem XpGain;
    public ParticleSystem LevelupReady;
    public int Range;
    public int Damage;
    public float ShootingDelay;
    public bool Multitarget;
    public bool UsesRange;
    public int MaxTargets;
    public int DamageAllocation;
    public GameObject DetectionRange;
    public TowerDetection towerDetection;
    public bool readyToLevelUp;

    public event System.Action<int, int> OnXPGain;
    
    public void EarnXP(int earnedXP)
    {
        XpGain.Play();
        XP += earnedXP;
        OnXPGain?.Invoke(XP, XPThreshhold);
        if (XP >= XPThreshhold && CurrentLevel < 4)
        {
            if (!readyToLevelUp)
            {
                LevelupReady.Play();
            }
            readyToLevelUp = true;
            
        }
    }

    public void LevelUp()
    {
        CurrentLevel++;
        XP = XP - XPThreshhold;

        Levelup.Play();
        OnLevelUp.Invoke();
        EnableTower();
        UpdateRange();

        readyToLevelUp = false;

    }
    public void UpdateRange()
    {
        DetectionRange.transform.localScale = new Vector3(Range, Range, Range);
    }
    public void LoadStats()
    {
        Range = TowerBaseStats[CurrentLevel].BaseRange;
        Damage = TowerBaseStats[CurrentLevel].BaseDamage;
        ShootingDelay = TowerBaseStats[CurrentLevel].BaseShootingDelay;
        Multitarget = TowerBaseStats[CurrentLevel].Multitarget;
        UsesRange = TowerBaseStats[CurrentLevel].UsesRange;
        MaxTargets = TowerBaseStats[CurrentLevel].MaxTargets;
        DamageAllocation = TowerBaseStats[CurrentLevel].DamageAllocation;
        XPThreshhold = TowerBaseStats[CurrentLevel].XPThreshhold;
        UpgradeCost = TowerBaseStats[CurrentLevel].UpgradeCost;
    }

    public void EnableTower()
    {
        TowerLevels[Mathf.Clamp(CurrentLevel - 1, 0, 4)].SetActive(false);
        TowerLevels[CurrentLevel].SetActive(true);

        
    }
}
