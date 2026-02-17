using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System;

public class S_Player : MonoBehaviour
{
    [SerializeField]
    private S_Enemy _enemy;

    [Header("FX")]

    [SerializeField]
    private AudioClip[] _damagedSoundClip;
    [SerializeField]
    private AudioClip _deadSoundClip;
    [SerializeField]
    private AudioClip _levelUpSoundClip;
    [SerializeField]
    private AudioClip[] _clickSoundClip;

    [SerializeField]
    private S_SlashEffect _slashEffect;

    [Header("UI")]
    [SerializeField]
    private TextMeshProUGUI _xpMaxText, _playerLevelText,
        _playerHealthText, _playerStrengthText, _playerDefenseText,
        _playerSpeedText, _playerStatsText, _pseudoText;

    private float _maxHealth, _strength, _defense, _speed, _maxXP, _gainXPMulti;
    private int _upStatsPoints;
    private string _pseudo;
    private int _level;
    private int _xp;
    private int _statsPoints;
    private float _health;

    private S_Timer _attackTimer;

    

    public S_HealthBar _healthBar { get; private set; }
    private Transform _healthBarTransform;
    private TextMeshProUGUI _healthText;

    private void Awake()
    {
        _healthText = GetComponent<TextMeshProUGUI>();
    }

    void Start()
    {
        //LoadPlayer();
        _attackTimer = GetComponent<S_Timer>();
    }

    void LateUpdate()
    {
        if (_healthBarTransform != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + Vector3.up * 1.5f);
            _healthBarTransform.position = screenPos;
        }
    }

    private void Update()
    {
        _attackTimer.IncreaseCooldown();

        if (_attackTimer.IsReady())
        {
            if (_enemy != null)
                Attack();

            _attackTimer.ResetCooldown();
        }
    }

    public void Attack()
    {
        _enemy.TakeDamage(_strength);
        _slashEffect.PlaySlash(_enemy.transform.position);
        _attackTimer.ResetCooldown();
    }
    public string GetPseudo()
    {
        return _pseudo;
    }
    public void ChangeTarget(S_Enemy enemy)
    {
        _enemy = enemy;
    }

    public void TakeDamage(float dmg)
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_damagedSoundClip, transform, 1f);

        float finalDamage = dmg - _defense;
        if (finalDamage < 0) finalDamage = 1;

        _health -= finalDamage;
        UpdateHealthText();

        if (_healthBar != null)
            _healthBar.SetHealth(_health);
        if (_health <= 0.0f)
        {
            _health = 0.0f;
            Die();
        }
    }

    private void Die()
    {
        S_GameManager.Instance.OnPlayerDefeated();
        ResetPlayerAtLevel();
        S_SoundManager.Instance.PlaySoundFXClip(_deadSoundClip, transform, 1f);
        Debug.Log("Game Over");
    }

    private void OnLevelUp()
    {
        S_SoundManager.Instance.PlaySoundFXClip(_levelUpSoundClip, transform, 1f);
        _level++;
        _xp = 0;
        _statsPoints += _upStatsPoints;
        _maxXP = Mathf.CeilToInt(_maxXP * _gainXPMulti);
        IncreaseHealth();
        
        if (_healthBar != null)
        {
            _healthBar.SetMaxHealth(_health);
            UpdateHealthText();
        }
    }
    public PlayerData GetPlayerData()
    {
        PlayerData data = new PlayerData
        {
            maxHealth = _maxHealth,
            strength = _strength,
            defense = _defense,
            speed = _speed,
            maxXP = _maxXP,
            gainXPMulti = _gainXPMulti,
            upStatsPoints = _upStatsPoints,
            level = _level,
            xp = _xp,
            statsPoints = _statsPoints,
            health = _health,
            pseudo = _pseudo
        };
        return data;
    }
    public void SetPlayerData( PlayerData data)
    {
        _maxHealth = data.maxHealth;
        _health = data.health;
        _strength = data.strength;
        _defense = data.defense;
        _speed = data.speed;
        _maxXP = data.maxXP;
        _gainXPMulti = data.gainXPMulti;
        _upStatsPoints = data.upStatsPoints;
        _level = data.level;
        _xp = data.xp;
        _statsPoints = data.statsPoints;
        _pseudo = data.pseudo;

        _healthBarTransform = transform.Find("HealthBarCanvas").Find("HealthBar");
        _healthText = transform.Find("HealthBarCanvas").Find("HealthBar").Find("HealthText").GetComponent<TextMeshProUGUI>();

        _healthBar = _healthBarTransform.GetComponent<S_HealthBar>();
        _healthBar.SetMaxHealth(_maxHealth);
        _healthBar.SetHealth(_health);

        _healthText.text = "" + _health;
        _healthBarTransform.localScale = new Vector3(1.3f, 1, 1);
        _attackTimer.Init(_speed);
    }
    #region Stats
    public void AddXP()
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_clickSoundClip, transform, 1f);
        _xp++;
        
        if (_xp >= _maxXP)
            OnLevelUp();

        UpdateText();
    }

    public void ResetPlayerAtLevel()
    {
        _xp = 0;
        _health = _maxHealth;
        UpdateHealthText();
        UpdateText();
    }

    public void AddHealth()
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_clickSoundClip, transform, 1f);
        if (_statsPoints > 0)
        {
            if (_health >= _maxHealth)
                _health = _maxHealth;
            else
            {
                _health++;
                _statsPoints--;
            }
            UpdateText();
            _healthText.text = "" + _health;
            _healthBar.SetHealth(_health);
        }
    }

    public void ReduceHealth()
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_clickSoundClip, transform, 1f);

        if (_health <= 0.0f)
            _health = 0;
        else
        {
            _health--;
            _statsPoints++;
        }

        UpdateText();
        _healthText.text = "" + _health;
        _healthBar.SetHealth(_health);
    }

    private void IncreaseHealth()
    {
        _maxHealth = Mathf.Ceil(_maxHealth * 1.1f);
        _health = _maxHealth;
        UpdateHealthText();
        UpdateText();
    }

    public void AddStrength()
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_clickSoundClip, transform, 1f);

        if (_statsPoints > 0)
        {
            _strength++;
            _statsPoints--;
            UpdateText();
        }
    }

    public void AddDefense()
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_clickSoundClip, transform, 1f);

        if (_statsPoints > 0)
        {
            _defense++;
            _statsPoints--;
            UpdateText();
        }
    }

    public void AddSpeed()
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_clickSoundClip, transform, 1f);

        if (_statsPoints > 0)
        {
            _speed++;
            _attackTimer.ChangeMaxCooldown(_speed);
            _statsPoints--;
            UpdateText();
        }
    }
    #endregion
    #region Save
    public void SavePlayer()
    {
        string path = Application.persistentDataPath + "/playerSave.json";

        PlayerData data = new PlayerData
        {
            maxHealth = _maxHealth,
            strength = _strength,
            defense = _defense,
            speed = _speed,
            maxXP = _maxXP,
            gainXPMulti = _gainXPMulti,
            upStatsPoints = _upStatsPoints,
            level = _level,
            xp = _xp,
            statsPoints = _statsPoints,
            health = _health,
            pseudo = _pseudo
        };

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);
        Debug.Log($" Sauvegarde réussie : {path}");
    }

    public void LoadPlayer()
    {
        string path = Application.persistentDataPath + "/playerSave.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);

            SetPlayerData(data);

            UpdateText();
            
            Debug.Log($"Données chargées à {path}!");
        }
        else
        {
            Debug.Log("Aucun fichier de sauvegarde trouvé. Un nouveau est créé ici : " + path);
            _level = 1;
            _xp = 0;
            _statsPoints = 0;
            _health = _maxHealth;
        }

        UpdateText();
    }
    #endregion
    
    public void UpdateText()
    {
        _playerHealthText.text = "Health : " + _health + " / " + _maxHealth;
        _playerStrengthText.text = "Strength : " + _strength;
        _playerDefenseText.text = "Defense : " + _defense;
        _playerSpeedText.text = "Speed : " + _speed;
        _playerStatsText.text = "Stats : " + _statsPoints;
        _xpMaxText.text = "XP : " + _xp + " / " + _maxXP;
        _playerLevelText.text = "Level : " + _level;
        _pseudoText.text = _pseudo;
    }

    public void UpdateHealthText()
    {
        _playerHealthText.text = "Health : " + _health + " / " + _maxHealth;
        _healthText.text = "" + _health;
        _healthBar.SetHealth(_health);
    }
}
