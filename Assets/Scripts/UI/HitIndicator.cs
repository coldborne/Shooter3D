using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HitIndicator : MonoBehaviour
{
    private const float FullCircle = 360f;

    [SerializeField] private Image[] _sectors;
    [SerializeField] private string[] _directionTitles;
    [SerializeField] private Color _hitColor = new Color(0.949f, 0.561f, 0.545f, 0.95f);
    [SerializeField] private float _sectorShowDuration = 0.8f;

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
    private float[] _sectorTimesLeft;
    private float _chipTimeLeft;

    public void Init(Player player)
    {
        _player = player;
        _player.Damaged += ShowHit;
        _sectorTimesLeft = new float[_sectors.Length];
        HideAll();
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
        for (int sectorIndex = 0; sectorIndex < _sectors.Length; sectorIndex++)
        {
            UpdateSector(sectorIndex);
        }

        UpdateChip();
    }

    private void ShowHit(Hit hit)
    {
        Vector3 sourceDirection = _player.transform.InverseTransformDirection(-hit.Direction);
        float angle = Mathf.Atan2(sourceDirection.x, sourceDirection.z) * Mathf.Rad2Deg;
        float sectorAngle = FullCircle / _sectors.Length;
        int index = (Mathf.RoundToInt(angle / sectorAngle) % _sectors.Length + _sectors.Length) % _sectors.Length;

        _sectorTimesLeft[index] = _sectorShowDuration;
        _sectors[index].enabled = true;
        _sectors[index].color = _hitColor;

        float radians = index * sectorAngle * Mathf.Deg2Rad;
        _chip.anchoredPosition = new Vector2(Mathf.Sin(radians), Mathf.Cos(radians)) * _chipDistance;
        _chipTitleText.text = string.Format(_titleFormat, hit.Title, hit.Amount);
        _chipDirectionText.text = _directionTitles[index];
        _chipIcon.sprite = hit.Icon;
        _chipIcon.enabled = hit.Icon != null;
        _chipGroup.alpha = 1f;
        _chipTimeLeft = _showDuration;
    }

    private void UpdateSector(int sectorIndex)
    {
        if (_sectorTimesLeft[sectorIndex] <= 0f)
        {
            return;
        }

        _sectorTimesLeft[sectorIndex] -= Time.deltaTime;
        Image sector = _sectors[sectorIndex];

        if (_sectorTimesLeft[sectorIndex] <= 0f)
        {
            sector.enabled = false;
            return;
        }

        Color color = _hitColor;
        color.a *= _sectorTimesLeft[sectorIndex] / _sectorShowDuration;
        sector.color = color;
    }

    private void UpdateChip()
    {
        if (_chipTimeLeft <= 0f)
        {
            return;
        }

        _chipTimeLeft -= Time.deltaTime;
        _chipGroup.alpha = Mathf.Clamp01(_chipTimeLeft / _showDuration);
    }

    private void HideAll()
    {
        foreach (Image sector in _sectors)
        {
            sector.enabled = false;
        }

        _chipGroup.alpha = 0f;
        _chipTimeLeft = 0f;
    }
}
