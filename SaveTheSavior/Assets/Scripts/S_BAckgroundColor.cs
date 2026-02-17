using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class S_BackgroundColor : MonoBehaviour
{
    [Header("Références UI")]
    [SerializeField] private Image background;
    [SerializeField] private Slider hueSlider;

    private float _s = 0.6f;
    private float _v = 0.6f;

    public GameObject SaveUsername;
    private string username;

    private void Start()
    {
        SaveUsername = GameObject.FindGameObjectWithTag("SaveUsername");
        username = SaveUsername.GetComponent<S_UserLogin>().m_text;
        LoadBackgroundColor();
    }

    public void OnHueChanged()
    {
        Color newColor = Color.HSVToRGB(hueSlider.value, _s, _v);

        background.color = new Color(newColor.r, newColor.g, newColor.b, 0.30f);
    }
    public BackgroundColorData GetBackgroundColorData()
    {
        return new BackgroundColorData
        {
            s = _s,
            v = _v,
            hueSliderValue = hueSlider.value
        };
    }
    public void SetBackgroundColorData(BackgroundColorData data)
    {
        _s = data.s;
        _v = data.v;
        hueSlider.value = data.hueSliderValue;
    }
    public void SaveBackgroundColor()
    {
        string path = Application.persistentDataPath + $"/{username}backgroundColorSave.json";

        BackgroundColorData data = new BackgroundColorData
        {
            s = _s,
            v = _v,
            hueSliderValue = hueSlider.value
        };
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        Debug.Log($" Sauvegarde réussie : {path}");
    }

    public void LoadBackgroundColor()
    {
        string path = Application.persistentDataPath + $"/{username}backgroundColorSave.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            BackgroundColorData data = JsonUtility.FromJson<BackgroundColorData>(json);

            _s = data.s;
            _v = data.v;
            hueSlider.value = data.hueSliderValue;
            Debug.Log($"Données chargées à {path}!");
        }
        else
        {
            Debug.Log("Aucun fichier de sauvegarde trouvé. Un nouveau est créé ici : " + path);
            hueSlider.minValue = 0f;
            hueSlider.maxValue = 1f;
            hueSlider.value = 0f;
        }

        OnHueChanged();
    }
}
