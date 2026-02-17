using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class S_SoundManager : MonoBehaviour
{
    [SerializeField]
    private AudioSource _audioSource;

    [SerializeField]
    private Toggle _toggle;

    [SerializeField]
    private AudioSource soundFXObject;

    private bool _isMuted;
    public GameObject SaveUsername;
    private string username;

    private static S_SoundManager instance = null;
    public static S_SoundManager Instance => instance;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        else
        {
            instance = this;
        }
    }

    private void Start()
    {
        SaveUsername = GameObject.FindGameObjectWithTag("SaveUsername");
        username = SaveUsername.GetComponent<S_UserLogin>().m_text;
        LoadOnOff();
    }

    public void PlaySoundFXClip(AudioClip audioClip, Transform spawnTransform, float volume)
    {
        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip;

        audioSource.volume = volume;

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    public void PlayRandomSoundFXClip(AudioClip[] audioClip, Transform spawnTransform, float volume)
    {
        int rand = Random.Range(0, audioClip.Length);

        AudioSource audioSource = Instantiate(soundFXObject, spawnTransform.position, Quaternion.identity);

        audioSource.clip = audioClip[rand];

        audioSource.volume = volume;

        audioSource.Play();

        float clipLength = audioSource.clip.length;

        Destroy(audioSource.gameObject, clipLength);
    }

    public void OnOff()
    {
        _isMuted = !_isMuted;

        CheckIsMuted();
    }

    public void SaveOnOff()
    {
        string path = Application.persistentDataPath + $"/{username}soundSave.json";

        SoundData data = new SoundData
        {
            isMuted = _isMuted,
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        Debug.Log($" Sauvegarde réussie : {path}");
    }

    public void LoadOnOff()
    {
        string path = Application.persistentDataPath + $"/{username}soundSave.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SoundData data = JsonUtility.FromJson<SoundData>(json);
            _isMuted = data.isMuted;

            Debug.Log($"Données chargées à {path}!");
        }
        else
        {
            Debug.Log("Aucun fichier de sauvegarde trouvé. Un nouveau est créé ici : " + path);
            _isMuted = false;
        }
        CheckIsMuted();
    }

    private void CheckIsMuted()
    {
        if (_isMuted)
        {
            _audioSource.mute = true;
            _toggle.SetIsOnWithoutNotify(false);
        }
        else
        {
            _audioSource.mute = false;
            _toggle.SetIsOnWithoutNotify(true);
        }
    }
}
