using UnityEngine;

public class S_Timer : MonoBehaviour
{
    [HideInInspector]
    public float _maxCooldown, _actualCooldown;

    public void Init(float maxCooldown)
    {
        _actualCooldown = 0.0f;
        _maxCooldown = 16 / maxCooldown;
    }

    public void ResetCooldown()
    {
        _actualCooldown = 0.0f;
    }

    public void IncreaseCooldown()
    {
        _actualCooldown += Time.deltaTime * S_GameManager.GameSpeed;
    }

    public void ChangeMaxCooldown(float moreOrLess)
    {
        _maxCooldown = 16 / moreOrLess;
    }

    public bool IsReady()
    {
        return _actualCooldown >= _maxCooldown;
    }
}