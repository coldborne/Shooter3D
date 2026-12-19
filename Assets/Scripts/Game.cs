using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    private const float PausedTimeScale = 0f;
    private const float NormalTimeScale = 1f;

    [SerializeField] private Player _player;

    private float _startTime;

    public event Action Ended;

    public float PlayTime { get; private set; }

    private void OnEnable()
    {
        _player.Died += EndGame;
    }

    private void OnDisable()
    {
        _player.Died -= EndGame;
    }

    private void Start()
    {
        _startTime = Time.time;
    }

    [ContextMenu("Restart")]
    public void Restart()
    {
        Time.timeScale = NormalTimeScale;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void EndGame()
    {
        PlayTime = Time.time - _startTime;
        DetachCamera();
        _player.gameObject.SetActive(false);
        Time.timeScale = PausedTimeScale;
        Ended?.Invoke();
    }

    private void DetachCamera()
    {
        if (_player.Camera != null)
        {
            _player.Camera.transform.SetParent(null, true);
        }
    }
}