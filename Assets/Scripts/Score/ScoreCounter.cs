using System;
using UnityEngine;

public class ScoreCounter : MonoBehaviour
{
    private int _score;
    private int _killCount;

    public event Action<int> Changed;
    public event Action<int> Rewarded;

    public int Score => _score;
    public int KillCount => _killCount;

    private void Awake()
    {
        foreach (Enemy enemy in FindObjectsByType<Enemy>(FindObjectsSortMode.None))
        {
            Track(enemy);
        }
    }

    public void Track(Enemy enemy)
    {
        enemy.Died += Reward;
    }

    private void Reward(Enemy enemy)
    {
        enemy.Died -= Reward;

        _score += enemy.ScoreReward;
        _killCount++;

        Rewarded?.Invoke(enemy.ScoreReward);
        Changed?.Invoke(_score);
    }
}
