using System.IO;
using UnityEngine;

public static class FileController
{
    public static void GTDWriteFile<T>(T writeObj)
    {
        var writeJson = JsonUtility.ToJson(writeObj);
        string path = System.IO.Path.Combine(Application.persistentDataPath, GTDFileName(typeof(T)));
        File.WriteAllText(path, writeJson);
    }
    public static T GTDReadFile<T>() where T : IPersistentData, new()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, GTDFileName(typeof(T)));

        if (File.Exists(path))
        {
            try
            {
                string rawText = File.ReadAllText(path);
                T data = (T)JsonUtility.FromJson<T>(rawText);

                if (data != null)
                {
                    return data;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"Error reading out data, generating new file | {e.Message}");                
            }            
        }

        return new T();
    }
    private static string GTDFileName(System.Type Type)
    {
        return Type switch
        {
            _ when Type == typeof(Settings) => "config.cfg",
            _ when Type == typeof(Save) => "save.sav",
            _ => "GTDFileNameError.error"
        };
    }
}

