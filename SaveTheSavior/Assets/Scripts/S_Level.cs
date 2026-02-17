using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.IO;

public class S_Level : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _levelText;

    [SerializeField]
    private AudioClip _saveSoundClip;

    private int _stageLevel;
    public GameObject SaveUsername;
    private string username;

    void Start()
    {
        SaveUsername = GameObject.FindGameObjectWithTag("SaveUsername");
        username = SaveUsername.GetComponent<S_UserLogin>().m_text;
        LoadStageLevel();
    }

    public void GoToNextStage()
    {
        _levelText = GameObject.Find("StageLevelText").GetComponent<TextMeshProUGUI>();
        _stageLevel++;
        _levelText.text = "Level : " + _stageLevel;
    }

    public void SaveStageLevel()
    {
        string path = Application.persistentDataPath + $"/{username}stageLevelSave.json";

        LevelData data = new LevelData
        {
            stageLevel = _stageLevel,
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        S_SoundManager.Instance.PlaySoundFXClip(_saveSoundClip, transform, 1f);
        Debug.Log($" Sauvegarde réussie : {path}");
    }

    public void LoadStageLevel()
    {
        string path = Application.persistentDataPath + $"/{username}stageLevelSave.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            LevelData data = JsonUtility.FromJson<LevelData>(json);
            _stageLevel = data.stageLevel;

            Debug.Log($"Données chargées à {path}!");
        }
        else
        {
            Debug.Log("Aucun fichier de sauvegarde trouvé. Un nouveau est créé ici : " + path);
            _stageLevel = 1;
        }

        _levelText.text = "Level : " + _stageLevel;
    }
}
