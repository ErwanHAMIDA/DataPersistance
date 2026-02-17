using UnityEngine;
using UnityEngine.UI;

public class S_HealthBar : MonoBehaviour
{
    public Slider _healthBar;

    public void SetHealth(float health)
    {
        _healthBar.value = health;
    }

    public void SetMaxHealth(float health)
    {
        _healthBar.maxValue = health;
        _healthBar.value = health;
    }
}
