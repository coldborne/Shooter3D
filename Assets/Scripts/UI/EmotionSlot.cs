using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EmotionSlot : MonoBehaviour
{
    [SerializeField] private Image _background;
    [SerializeField] private Image _selectionFrame;
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _keyText;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private Color _idleColor = new Color(1f, 1f, 1f, 0.75f);
    [SerializeField] private Color _selectedColor = Color.white;
    [SerializeField] private Color _attackColor = new Color(0.761f, 0.322f, 0.306f);
    [SerializeField] private Color _healColor = new Color(0.184f, 0.42f, 0.31f);
    [SerializeField] private float _selectedScale = 1.12f;

    public Emotion Emotion { get; private set; }

    public void Show(Emotion emotion, int key)
    {
        Emotion = emotion;
        _icon.sprite = emotion.Icon;
        _icon.enabled = emotion.Icon != null;
        _keyText.text = key.ToString();
        _titleText.text = emotion.Title;
        _titleText.color = emotion.IsHealing ? _healColor : _attackColor;
        SetSelected(false);
    }

    public void SetSelected(bool isSelected)
    {
        _background.color = isSelected ? _selectedColor : _idleColor;
        _selectionFrame.enabled = isSelected;
        transform.localScale = Vector3.one * (isSelected ? _selectedScale : 1f);
    }
}
