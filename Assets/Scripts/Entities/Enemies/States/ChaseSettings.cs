using System;
using UnityEngine;

[Serializable]
public class ChaseSettings
{
    [SerializeField] private float _attackDistance = 12f;
    [SerializeField] private float _aimAngle = 10f;
    [SerializeField] private float _loseSightTime = 3f;
    [SerializeField] private float _repathInterval = 0.25f;
    [SerializeField] private Emotion[] _emotions;

    public float AttackDistance => _attackDistance;
    public float AimAngle => _aimAngle;
    public float LoseSightTime => _loseSightTime;
    public float RepathInterval => _repathInterval;

    public Emotion GetRandomEmotion()
    {
        if (_emotions == null || _emotions.Length == 0)
        {
            return null;
        }

        return _emotions[UnityEngine.Random.Range(0, _emotions.Length)];
    }
}
