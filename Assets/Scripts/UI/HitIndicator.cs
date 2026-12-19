using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HitIndicator : MonoBehaviour
{
    private const float FullCircle = 360f;

    [SerializeField] private Image[] _sectors;
    [SerializeField] private string[] _directionTitles;
    [SerializeField] private Color _idleColor = new Color(1f, 1f, 1f, 0.3f);
    [SerializeField] private Color _hitColor = new Color(0.949f, 0.561f, 0.545f, 0.95f);

    [Header("Chip")]
    [SerializeField] private RectTransform _chip;
    [SerializeField] private CanvasGroup _chipGroup;
    [SerializeField] private Image _chipIcon;
    [SerializeField] private TMP_Text _chipTitleText;
    [SerializeField] private TMP_Text _chipDirectionText;
    [SerializeField] private string _titleFormat = "{0} -{1}";
    [SerializeField] private float _chipDistance = 290f;
    [SerializeField] private float _showDuration = 1f;

    private Player _player;
    private int _activeIndex = -1;
    private float _timeLeft;

    public void Init(Player player)
    {
        _player = player;
        _player.Damaged += ShowHit;
        Hide();
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.Damaged -= ShowHit;
        }
    }

    private void Update()
    {
        if (_timeLeft <= 0f)
        {
            return;
        }

        _timeLeft -= Time.deltaTime;
        float strength = Mathf.Clamp01(_timeLeft / _showDuration);

        _chipGroup.alpha = strength;
        _sectors[_activeIndex].color = Color.Lerp(_idleColor, _hitColor, strength);

        if (_timeLeft <= 0f)
        {
            Hide();
        }
    }

    private void ShowHit(Hit hit)
    {
        Vector3 sourceDirection = _player.transform.InverseTransformDirection(-hit.Direction);
        float angle = Mathf.Atan2(sourceDirection.x, sourceDirection.z) * Mathf.Rad2Deg;
        float sectorAngle = FullCircle / _sectors.Length;
        int index = (Mathf.RoundToInt(angle / sectorAngle) % _sectors.Length + _sectors.Length) % _sectors.Length;

        Hide();
        _activeIndex = index;
        _timeLeft = _showDuration;
        _sectors[index].color = _hitColor;

        float radians = index * sectorAngle * Mathf.Deg2Rad;
        _chip.anchoredPosition = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * _chipDistance;
        _chipTitleText.text = string.Format(_titleFormat, hit.Title, hit.Amount);
        _chipDirectionText.text = _directionTitles[index];
        _chipIcon.sprite = hit.Icon;
        _chipIcon.enabled = hit.Icon != null;
        _chipGroup.alpha = 1f;
    }

    private void Hide()
    {
        foreach (Image sector in _sectors)
        {
            sector.color = _idleColor;
        }

        _chipGroup.alpha = 0f;
        _timeLeft = 0f;
    }
}
