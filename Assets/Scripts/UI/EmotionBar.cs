using System.Collections.Generic;
using UnityEngine;

public class EmotionBar : MonoBehaviour
{
    [SerializeField] private EmotionSlot _slotTemplate;
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _switchSound;

    private readonly List<EmotionSlot> _slots = new List<EmotionSlot>();
    private Weapon _weapon;

    public void Init(Player player)
    {
        _weapon = player.Weapon;
        _slotTemplate.gameObject.SetActive(false);

        for (int emotionIndex = 0; emotionIndex < player.Emotions.Count; emotionIndex++)
        {
            EmotionSlot slot = Instantiate(_slotTemplate, _slotTemplate.transform.parent);
            slot.gameObject.SetActive(true);
            slot.Show(player.Emotions[emotionIndex], emotionIndex + 1);
            _slots.Add(slot);
        }

        _weapon.EmotionChanged += Switch;
        Highlight(_weapon.Emotion);
    }

    private void OnDestroy()
    {
        if (_weapon != null)
        {
            _weapon.EmotionChanged -= Switch;
        }
    }

    private void Switch(Emotion emotion)
    {
        Highlight(emotion);
        _audioSource.PlayOneShot(_switchSound);
    }

    private void Highlight(Emotion emotion)
    {
        foreach (EmotionSlot slot in _slots)
        {
            slot.SetSelected(slot.Emotion == emotion);
        }
    }
}
