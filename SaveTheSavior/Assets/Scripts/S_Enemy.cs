using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class S_Enemy : MonoBehaviour
{
    [SerializeField]
    private float _health;

    private S_GameManager _gameManager;

    private S_Player _player;

    [SerializeField]
    private Sprite[] _sprites;

    private S_HealthBar _healthBar;
    private Transform _healthBarTransform;
    private TextMeshProUGUI _healthText;

    [SerializeField]
    private float _strength, _speed, _defense;

    [SerializeField]
    private AudioClip[] _damagedSoundClip;
    [SerializeField]
    private AudioClip _deadSoundClip;

    S_Timer _attackTimer;

    private void Awake()
    {
        _attackTimer = GetComponent<S_Timer>();
    }

    private void Start()
    {
        int rng = Random.Range(0, _sprites.Length - 1);
        this.GetComponent<SpriteRenderer>().sprite = _sprites[rng];

        _gameManager = GameObject.Find("GameManager").GetComponent<S_GameManager>();
        _player = GameObject.Find("Player").GetComponent<S_Player>();
        _healthBarTransform = transform.Find("Canvas").Find("EnemyHealthBar");
        _healthBar = _healthBarTransform.GetComponent<S_HealthBar>();
        _healthText = transform.Find("Canvas").Find("EnemyHealthBar").Find("EnemyHealthText").GetComponent<TextMeshProUGUI>();

        _healthBarTransform.localPosition = new Vector3(0, 200, 0);
        _healthBarTransform.localScale = new Vector3(1.3f, 1, 1);

        _healthBar.SetMaxHealth(_health);
        _healthText.text = "" + _health;

        _attackTimer.Init(_speed);
    }

    private void Update()
    {
        _attackTimer.IncreaseCooldown();

        if (_attackTimer.IsReady())
        {
            Attack();
            _attackTimer.ResetCooldown();
        }
    }

    public void Attack()
    {
        _player.TakeDamage(_strength);
        _attackTimer.ResetCooldown();
    }

    public void TakeDamage(float dmg)
    {
        S_SoundManager.Instance.PlayRandomSoundFXClip(_damagedSoundClip, transform, 1f);

        float finalDamage = dmg - _defense;
        if (finalDamage < 0) finalDamage = 1;

        _health -= finalDamage;
        _healthBar.SetHealth(_health);
        _healthText.text = "" + _health;
        if (_health <= 0.0f)
        {
            _health = 0.0f;
            Die();
        }
    }

    void Die()
    {
        _gameManager.OnEnemyDefeated();
        S_SoundManager.Instance.PlaySoundFXClip(_deadSoundClip, transform, 1f);
        Destroy(gameObject);
    }

    public void IncreaseStats(int enemyLevel)
    {
        float multiplier = 1.0f + 0.2f * enemyLevel;
        _health = Mathf.Ceil(_health * multiplier);
        _strength = Mathf.Ceil(_strength * multiplier);
        _defense = Mathf.Ceil(_defense * multiplier);
        _speed = Mathf.Ceil(_speed * multiplier);

        _attackTimer.ChangeMaxCooldown(_speed);
    }
}
