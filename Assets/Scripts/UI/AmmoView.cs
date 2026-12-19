using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AmmoView : MonoBehaviour
{
    [SerializeField] private Image _weaponIcon;
    [SerializeField] private Image _emotionIcon;
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private TMP_Text _countText;
    [SerializeField] private GameObject _reloadLabel;
    [SerializeField] private Image _pipTemplate;
    [SerializeField] private Color _filledColor = new Color(0.949f, 0.561f, 0.659f);
    [SerializeField] private Color _emptyColor = new Color(0.914f, 0.89f, 0.949f);
    [SerializeField] private string _countFormat = "{0}<size=45%><color=#625A75> / {1}</color></size>";

    private readonly List<Image> _pips = new List<Image>();
    private Weapon _weapon;

    public void Init(Weapon weapon)
    {
        _weapon = weapon;
        _pipTemplate.gameObject.SetActive(false);

        _weapon.Equipped += ShowWeapon;
        _weapon.AmmoChanged += ShowAmmo;
        _weapon.ReloadStarted += ShowReload;
        _weapon.ReloadFinished += HideReload;
        _weapon.EmotionChanged += ShowEmotion;

        if (_weapon.Config != null)
        {
            ShowWeapon(_weapon.Config);
        }

        if (_weapon.Emotion != null)
        {
            ShowEmotion(_weapon.Emotion);
        }

        ShowAmmo(_weapon.AmmoCount, _weapon.MagazineSize);
        _reloadLabel.SetActive(_weapon.IsReloading);
    }

    private void OnDestroy()
    {
        if (_weapon == null)
        {
            return;
        }

        _weapon.Equipped -= ShowWeapon;
        _weapon.AmmoChanged -= ShowAmmo;
        _weapon.ReloadStarted -= ShowReload;
        _weapon.ReloadFinished -= HideReload;
        _weapon.EmotionChanged -= ShowEmotion;
    }

    private void ShowWeapon(WeaponConfig config)
    {
        _titleText.text = config.Title;
        _weaponIcon.sprite = config.Icon;
        _weaponIcon.enabled = config.Icon != null;

        CreatePips(config.MagazineSize);
    }

    private void ShowEmotion(Emotion emotion)
    {
        _emotionIcon.sprite = emotion.Icon;
        _emotionIcon.enabled = emotion.Icon != null;
    }

    private void CreatePips(int count)
    {
        while (_pips.Count < count)
        {
            Image pip = Instantiate(_pipTemplate, _pipTemplate.transform.parent);
            pip.gameObject.SetActive(true);
            _pips.Add(pip);
        }

        for (int pipIndex = 0; pipIndex < _pips.Count; pipIndex++)
        {
            _pips[pipIndex].gameObject.SetActive(pipIndex < count);
        }
    }

    private void ShowAmmo(int count, int magazineSize)
    {
        _countText.text = string.Format(_countFormat, count, magazineSize);

        for (int pipIndex = 0; pipIndex < _pips.Count; pipIndex++)
        {
            _pips[pipIndex].color = pipIndex < count ? _filledColor : _emptyColor;
        }
    }

    private void ShowReload(float duration)
    {
        _reloadLabel.SetActive(true);
    }

    private void HideReload()
    {
        _reloadLabel.SetActive(false);
    }
}
