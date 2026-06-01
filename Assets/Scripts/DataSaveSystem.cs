using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class DataSaveSystem : MonoBehaviour
{
    public static DataSaveSystem Instance { get; private set; }
    private string FilePath;
    public SavedData settings;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        FilePath = Path.Combine(Application.persistentDataPath, "settings.json");

       Initialize();
    }
    
    public void Initialize()
    {
        if (File.Exists(FilePath))
        {
           Load();
        }
        else
        {
            CreateFile();
            Save();
        }
    }

    public void Save()
    {
        try 
    {
        if (File.Exists(FilePath))
            File.SetAttributes(FilePath, FileAttributes.Normal);

        string json = JsonUtility.ToJson(settings, true);
        File.WriteAllText(FilePath, json); 
    }
    catch (System.Exception e)
    {
        Debug.LogError("error: " + e.Message);
    }
    }

    public void Load()
    {
try
    {
        if (File.Exists(FilePath))
        {
            string json = File.ReadAllText(FilePath);
            settings = JsonUtility.FromJson<SavedData>(json);
        }
    }
    catch (System.Exception e)
    {
        Debug.LogError("Loading failure: " + e.Message);
    }
    }

    private void CreateFile()
    {
     settings = new SavedData();
     Save();
    }

}
