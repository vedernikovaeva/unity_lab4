using UnityEngine;
using System;
using System.Collections.Generic;
using System.IO;

[Serializable]
public class RecordEntry {
    public string name;
    public float time;
    public int hits;
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Налаштування Лабораторної 4")]
    public string currentPlayerName;
    public int collisions = 0;
    public float timer = 0;
    public bool isPlaying = false;
    public List<RecordEntry> records = new List<RecordEntry>();

    [Header("Події для старих скриптів")]
    public Action OnLose; 
    public int lives = 3;
    public int coins = 0;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
        LoadRecords();
    }

    void Update()
    {
        if (isPlaying) timer += Time.deltaTime;
    }

    public void LoseLife()
    {
        lives--;
        collisions++; 
        if (lives <= 0)
        {
            isPlaying = false;
            OnLose?.Invoke(); 
        }
    }

    public void AddCoin()
    {
        coins++;
        Debug.Log("Монет зібрано: " + coins);
    }

    public void SaveScore()
    {
        records.Add(new RecordEntry { 
            name = currentPlayerName, 
            time = timer, 
            hits = collisions 
        });
        string json = JsonUtility.ToJson(this);
        File.WriteAllText(Application.persistentDataPath + "/saves.json", json);
    }

    void LoadRecords()
    {
        string path = Application.persistentDataPath + "/saves.json";
        if (File.Exists(path)) JsonUtility.FromJsonOverwrite(File.ReadAllText(path), this);
    }
}