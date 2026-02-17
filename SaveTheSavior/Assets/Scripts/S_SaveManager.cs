using Firebase;
using Firebase.Database;
using Firebase.Extensions;
using Google.MiniJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class S_SaveManager : MonoBehaviour
{
    public static S_SaveManager instance;
    private DatabaseReference dbRef;
    private FirebaseDatabase firebaseDatabase;
    public GameObject player;
    GameObject SaveUsername;
    private const string basePath = "PlayerIDList";

    [SerializeField]
    float _basicStrength, _basicDefense, _basicSpeed, _basicHealth, _basicMaxHealth, _basicGainXPMulti;

    [SerializeField]
    int _basicUpStatsPoints, _basicLevel, _basicXP, _basicMaxXP, _basicStatsPoints;
    public void Awake()
    {
        instance = this;
        FirebaseApp app = FirebaseApp.DefaultInstance;
        firebaseDatabase = FirebaseDatabase.GetInstance(app, "https://savethesavior-c5922-default-rtdb.europe-west1.firebasedatabase.app/");
        dbRef = firebaseDatabase.RootReference;
        SaveUsername = GameObject.FindGameObjectWithTag("SaveUsername");
        string username = SaveUsername.GetComponent<S_UserLogin>().m_text;
        Load(username);
    }
    public void Saving()
    {
        instance = this;
        DontDestroyOnLoad(gameObject);

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            if (task.Result == DependencyStatus.Available)
            {
                PlayerData data = player.GetComponent<S_Player>().GetPlayerData();
                string jsonPlayer = JsonUtility.ToJson(data);
                dbRef.Child(data.pseudo).Child("Player Stats").SetRawJsonValueAsync(jsonPlayer);
                Debug.Log("Firebase initialisé avec succès !");
            }
            else
            {
                Debug.LogError("Firebase non disponible : " + task.Result);
            }
        });

    }
    public void Load(string username)
    {
        dbRef.Child(username).Child("Player Stats").GetValueAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsFaulted)
            {
                Debug.LogError($"Error loading data for {username}: {task.Exception}");
            }
            else if (task.IsCompleted)
            {
                DataSnapshot snapshot = task.Result;
                if (snapshot.Exists)
                {
                    string json = snapshot.GetRawJsonValue();
                    if (!string.IsNullOrEmpty(json))
                    {
                        PlayerData loadedData = JsonUtility.FromJson<PlayerData>(json);
                        if (player != null)
                        {
                            S_Player playerScript = player.GetComponent<S_Player>();
                            if (playerScript != null)
                            {
                                playerScript.SetPlayerData(loadedData);
                                
                                playerScript.UpdateText();
                                Debug.Log($"Successfully loaded data for {username}.");
                            }
                            else
                            {
                                Debug.LogError("S_Player script not found on the player GameObject. Cannot set player data.");
                            }
                        }
                        else
                        {
                            Debug.LogError("Player GameObject is not assigned in the S_SaveManager. Cannot set player data.");
                        }
                    }
                    else
                    {
                        Debug.LogWarning($"No JSON data found for {username} at path: .");
                    }
                }
                else
                {
                    Debug.Log($"No player data found for user: {username}");
                    PlayerData data = new PlayerData
                    {
                        maxHealth = _basicMaxHealth,
                        strength = _basicStrength,
                        defense = _basicDefense,
                        speed = _basicSpeed,
                        maxXP = _basicMaxXP,
                        gainXPMulti = _basicGainXPMulti,
                        upStatsPoints = _basicUpStatsPoints,
                        level = _basicLevel,
                        xp = _basicXP,
                        statsPoints = _basicStatsPoints,
                        health = _basicHealth,
                        pseudo = username,
                    };
                    S_Player playerScript = player.GetComponent<S_Player>();
                    if (playerScript != null)
                    {
                        playerScript.SetPlayerData(data);
                        playerScript.UpdateText();
                        playerScript.UpdateHealthText();
                        
                        Debug.Log($"Successfully loaded data for {username}.");
                    }

                }
            }
        });
    }
}
