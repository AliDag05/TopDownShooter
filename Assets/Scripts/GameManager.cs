using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private GameObject _startScreenPanel;

    private static bool _isRestarting = false;

    private void Start()
    {
        if (_isRestarting) 
        {
            _isRestarting = false;
            GameStart();        
        }

        else
        {
            Time.timeScale = 0f;
            _startScreenPanel.SetActive(true);
            _gameOverPanel.SetActive(false);
        }  
    }

    public void GameOver()
    {
        Time.timeScale = 0f;
        _gameOverPanel.SetActive(true);
    }

    public void GameStart()
    {
        Time.timeScale = 1f;
        _startScreenPanel.SetActive(false);
        _gameOverPanel.SetActive(false);
    }

    public void Restart()
    {
        _isRestarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);       
    }

    public void BackToMenu()
    {
        _isRestarting = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
