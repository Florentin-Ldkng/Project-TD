using System.Collections.Generic;

public class Save : IPersistentData
{
    /// <summary>
    /// index = towerID, value = latestunlockedlevel
    /// </summary>
    public List<int> unlocks;
    public bool firstStart;
    public Save()
    {
        unlocks = new List<int>();
        
        for (int i = 0; i < 14; i++)
        {
            unlocks.Add(0);
        }
        firstStart = true;
    }
}
