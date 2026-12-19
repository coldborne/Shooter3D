using System;
using UnityEngine;

[Serializable]
public class FaceStage
{
    [SerializeField] private string _title;
    [SerializeField] private GameObject _face;
    [SerializeField, Range(0f, 1f)] private float _minHealthRatio;
    [SerializeField] private Color _skinTint = Color.white;
    [SerializeField, Range(0f, 1f)] private float _skinTintStrength;

    public string Title => _title;
    public GameObject Face => _face;
    public float MinHealthRatio => _minHealthRatio;
    public Color SkinTint => _skinTint;
    public float SkinTintStrength => _skinTintStrength;
}
