using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;

    [SerializeField] private Player _player;

    public event Action Ended;

    private void OnEnable()
    {
        _player.Died += EndGame;
    }

    private void OnDisable()
    {
        _player.Died -= EndGame;
    }

    [ContextMenu("Restart")]
    public void Restart()
    {
        Time.timeScale = NormalTimeScale;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void EndGame()
    {
        _player.gameObject.SetActive(false);
        Time.timeScale = PausedTimeScale;
        Ended?.Invoke();
    }
}