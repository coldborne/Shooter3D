using TMPro;
using UnityEngine;

public class ScoreView : MonoBehaviour
{
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private CanvasGroup _rewardGroup;
    [SerializeField] private TMP_Text _rewardText;
    [SerializeField] private string _rewardFormat = "+{0} · враг повержен";
    [SerializeField] private float _rewardDuration = 1.5f;
    [SerializeField] private float _fadeDuration = 0.4f;

    private ScoreCounter _scoreCounter;
    private float _rewardTimeLeft;

    public void Init(ScoreCounter scoreCounter)
    {
        _scoreCounter = scoreCounter;
        _scoreCounter.Changed += ShowScore;
        _scoreCounter.Rewarded += ShowReward;

        ShowScore(_scoreCounter.Score);
        _rewardGroup.alpha = 0f;
    }

    private void OnDestroy()
    {
        if (_scoreCounter == null)
        {
            return;
        }

        _scoreCounter.Changed -= ShowScore;
        _scoreCounter.Rewarded -= ShowReward;
    }

    private void Update()
    {
        if (_rewardTimeLeft <= 0f)
        {
            return;
        }

        _rewardTimeLeft -= Time.deltaTime;
        _rewardGroup.alpha = Mathf.Clamp01(_rewardTimeLeft / _fadeDuration);
    }

    private void ShowScore(int score)
    {
        _scoreText.text = NumberText.Group(score);
    }

    private void ShowReward(int points)
    {
        _rewardText.text = string.Format(_rewardFormat, NumberText.Group(points));
        _rewardTimeLeft = _rewardDuration;
        _rewardGroup.alpha = 1f;
    }
}
