using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    [SerializeField] private GameObject _damageUpPanel;

    private PlayerShooting _playerShooting;
    private PlayerXP _playerXP;

    private void Awake()
    {
        _playerXP = GetComponent<PlayerXP>();
        _playerShooting = GetComponent<PlayerShooting>();
    }

    private void OnEnable()
    {
        _playerXP.OnLevelUp += HandleLevelUp;
    }

    private void OnDisable()
    {
        _playerXP.OnLevelUp -= HandleLevelUp; 
    }

    private void HandleLevelUp(int newLevel)
    {
        if (newLevel <= 1) return;
        Time.timeScale = 0f;
        _damageUpPanel.SetActive(true);
    }

    public void UpgradeDamage()
    {
        _playerShooting.IncreaseDamage(1);
        _damageUpPanel.SetActive(false);
        Time.timeScale = 1f;

    }
}
