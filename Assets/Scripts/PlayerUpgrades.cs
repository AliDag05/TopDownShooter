using UnityEngine;

public class PlayerUpgrades : MonoBehaviour
{
    [SerializeField] private GameObject _upgradePanel;

    private PlayerShooting _playerShooting;
    private PlayerMovement _playerMovement;
    private PlayerXP _playerXP;

    private void Awake()
    {
        _playerXP = GetComponent<PlayerXP>();
        _playerShooting = GetComponent<PlayerShooting>();
        _playerMovement = GetComponent<PlayerMovement>();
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
        _upgradePanel.SetActive(true);
    }

    public void UpgradeDamage()
    {
        _playerShooting.IncreaseDamage(1);
        _upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void UpgradeFireRate()
    {
        _playerShooting.IncreaseFireRate(0.85f);
        _upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    public void UpgradeSpeed()
    {
        _playerMovement.IncreaseSpeed(1);
        _upgradePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}
