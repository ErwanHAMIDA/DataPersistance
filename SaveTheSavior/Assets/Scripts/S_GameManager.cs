using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class S_GameManager : MonoBehaviour
{
    [Header("Player & Enemy")]
    [SerializeField] private S_Player _player;
    [SerializeField] private GameObject _enemyPrefab;

    private S_Level _levelManager;
    private S_Enemy _currentEnemy;

    private int _enemyLevel = 0;
    private int _enemyDeathNumber = 0;
    private int _maxEnemyPerLevel = 10;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI _speedGameText;
    [SerializeField] private TextMeshProUGUI _enemyDeadNumberText;

    [Header("Audio")]
    [SerializeField] private AudioClip _clickSpeedAudioClip;

    [HideInInspector]
    public static float GameSpeed { get; set; } = 1.0f;

    private static S_GameManager instance;
    public static S_GameManager Instance => instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

    }

    private void InitializeGameScene()
    {
        _levelManager = new S_Level();

        if (_speedGameText == null)
        {
            _speedGameText = GameObject.Find("SpeedGameText")?.GetComponent<TextMeshProUGUI>();
            if (_speedGameText == null)
                Debug.LogError("SpeedGameText non trouvé !");
        }

        if (_enemyDeadNumberText == null)
        {
            _enemyDeadNumberText = GameObject.Find("EnemyDeadText")?.GetComponent<TextMeshProUGUI>();
            if (_enemyDeadNumberText != null)
                _enemyDeadNumberText.text = $"Kills : {_enemyDeathNumber} / {_maxEnemyPerLevel}";
            else
                Debug.LogError("EnemyDeadText non trouvé !");
        }
        else
            _enemyDeadNumberText.text = $"Kills : {_enemyDeathNumber} / {_maxEnemyPerLevel}";


        if (_player == null)
        {
            _player = GameObject.Find("Player")?.GetComponent<S_Player>();
            if (_player == null)
                Debug.LogError("Player non trouvé !");
        }

        SpawnEnemy();
    }

    private void Start()
    {
        InitializeGameScene();
    }

    private void SpawnEnemy()
    {
        if (_enemyPrefab == null)
        {
            Debug.LogError("enemyPrefab non assigné dans l'inspector !");
            return;
        }

        _enemyLevel++;
        GameObject enemyGO = Instantiate(_enemyPrefab, Vector3.zero, Quaternion.identity);
        
        _currentEnemy = enemyGO.GetComponent<S_Enemy>();
        if (_currentEnemy != null)
        {
            _currentEnemy.IncreaseStats(_enemyLevel);
            _player?.ChangeTarget(_currentEnemy);
        }
        else
        {
            Debug.LogError("L'ennemi instancié n'a pas de composant S_Enemy !");
        }
    }

    public void OnEnemyDefeated()
    {
        _enemyDeathNumber++;
        _player?.AddXP();

        if (_enemyDeathNumber >= _maxEnemyPerLevel)
        {
            _levelManager.GoToNextStage();
            _enemyDeathNumber = 0;
        }

        _enemyDeadNumberText?.SetText($"Kills : {_enemyDeathNumber} / {_maxEnemyPerLevel}");
        SpawnEnemy();
    }

    public void OnPlayerDefeated()
    {
        _enemyDeathNumber = 0;
        _enemyDeadNumberText?.SetText($"Kills : {_enemyDeathNumber} / {_maxEnemyPerLevel}");
    }

    public void ChangeGameSpeed()
    {
        if (_speedGameText == null)
            _speedGameText = GameObject.Find("SpeedGameText")?.GetComponent<TextMeshProUGUI>();

        S_SoundManager.Instance?.PlaySoundFXClip(_clickSpeedAudioClip, transform, 1f);

        switch (GameSpeed)
        {
            case 1.0f:
                GameSpeed = 2.0f;
                _speedGameText?.SetText("X2");
                break;
            case 2.0f:
                GameSpeed = 4.0f;
                _speedGameText?.SetText("X4");
                break;
            case 4.0f:
                GameSpeed = 1.0f;
                _speedGameText?.SetText("X1");
                break;
        }
    }

    public void OnQuit()
    {
        Application.Quit();
    }
}
