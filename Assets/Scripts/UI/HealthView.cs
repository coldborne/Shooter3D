using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthView : MonoBehaviour
{
    [SerializeField] private Image[] _segments;
    [SerializeField] private TMP_Text _valueText;
    [SerializeField] private TMP_Text _stateText;
    [SerializeField] private Color[] _stageColors;
    [SerializeField] private Color _emptyColor = new Color(0.914f, 0.89f, 0.949f);
    [SerializeField] private string _valueFormat = "{0}<size=65%><color=#625A75> / {1}</color></size>";
    [SerializeField] private string _stateFormat = "Состояние: <color=#3B3449>{0}</color>";

    private Player _player;
    private int _stageIndex;

    public void Init(Player player)
    {
        _player = player;
        _player.HealthChanged += ShowHealth;
        _player.Appearance.FaceChanged += ShowStage;

        ShowStage(Mathf.Max(0, player.Appearance.StageIndex));
    }

    private void OnDestroy()
    {
        if (_player == null)
        {
            return;
        }

        _player.HealthChanged -= ShowHealth;
        _player.Appearance.FaceChanged -= ShowStage;
    }

    private void ShowStage(int stageIndex)
    {
        _stageIndex = Mathf.Clamp(stageIndex, 0, _stageColors.Length - 1);
        FaceStage stage = _player.Appearance.CurrentStage;
        _stateText.text = string.Format(_stateFormat, stage != null ? stage.Title : string.Empty);

        ShowHealth(_player.Health, _player.MaxHealth);
    }

    private void ShowHealth(int value, int maxValue)
    {
        _valueText.text = string.Format(_valueFormat, value, maxValue);

        int filledCount = Mathf.CeilToInt((float)value / maxValue * _segments.Length);
        Color filledColor = _stageColors[_stageIndex];

        for (int segmentIndex = 0; segmentIndex < _segments.Length; segmentIndex++)
        {
            _segments[segmentIndex].color = segmentIndex < filledCount ? filledColor : _emptyColor;
        }
    }
}
