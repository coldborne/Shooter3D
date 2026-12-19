using System;
using UnityEngine;

[Serializable]
public class PatrolSettings
{
    [SerializeField] private float _minPointDistance = 6f;
    [SerializeField] private float _maxPointDistance = 20f;
    [SerializeField] private float _sampleDistance = 2f;
    [SerializeField] private int _candidatePointCount = 8;
    [SerializeField] private int _visitedPointMemoryCount = 6;
    [SerializeField] private float _forwardPreference = 4f;
    [SerializeField] private float _minWaitTime = 1f;
    [SerializeField] private float _maxWaitTime = 3f;
    [SerializeField] private float _lookAroundAngle = 120f;
    [SerializeField] private float _maxWalkTime = 15f;

    public float MinPointDistance => _minPointDistance;
    public float MaxPointDistance => _maxPointDistance;
    public float SampleDistance => _sampleDistance;
    public int CandidatePointCount => _candidatePointCount;
    public int VisitedPointMemoryCount => _visitedPointMemoryCount;
    public float ForwardPreference => _forwardPreference;
    public float MinWaitTime => _minWaitTime;
    public float MaxWaitTime => _maxWaitTime;
    public float LookAroundAngle => _lookAroundAngle;
    public float MaxWalkTime => _maxWalkTime;
}
