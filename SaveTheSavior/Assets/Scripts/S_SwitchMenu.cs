using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class S_SwitchMenu : MonoBehaviour
{
    private bool _isActive = false;
    private float _tempGameSpeed;
    private Image _fillBar;
    private Image _borderBar;
    private TextMeshProUGUI _textBar;
    private TextMeshProUGUI _enemyDeadText;

    [SerializeField]
    private AudioClip _enterMenuSoundClip;

    public void Switch()
    {
        _fillBar = GameObject.Find("EnemyFill").GetComponent<Image>();
        _borderBar = GameObject.Find("EnemyBorder").GetComponent<Image>();
        _textBar = GameObject.Find("EnemyHealthText").GetComponent<TextMeshProUGUI>();
        _enemyDeadText = GameObject.Find("EnemyDeadText").GetComponent<TextMeshProUGUI>();

        S_SoundManager.Instance.PlaySoundFXClip(_enterMenuSoundClip, transform, 1f);

        if (S_GameManager.GameSpeed != 0)
            _tempGameSpeed = S_GameManager.GameSpeed;

        _isActive = !_isActive;
        this.gameObject.SetActive(_isActive);

        if (_isActive)
        {
            _fillBar.enabled = false;
            _borderBar.enabled = false;
            _textBar.enabled = false;
            _enemyDeadText.enabled = false;
            S_GameManager.GameSpeed = 0;
        }
        else
        {
            _fillBar.enabled = true;
            _borderBar.enabled = true;
            _textBar.enabled = true;
            _enemyDeadText.enabled = true;
            S_GameManager.GameSpeed = _tempGameSpeed;
        }
    }
}
