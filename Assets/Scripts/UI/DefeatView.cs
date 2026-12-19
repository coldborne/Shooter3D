using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DefeatView : MonoBehaviour
{
    private const int SecondsInMinute = 60;

    [SerializeField] private CanvasGroup _group;
    [SerializeField] private TMP_Text _scoreText;
    [SerializeField] private TMP_Text _killCountText;
    [SerializeField] private TMP_Text _timeText;
    [SerializeField] private Button _restartButton;
    [SerializeField] private string _timeFormat = "{0:00}:{1:00}";

    private Game _game;
    private ScoreCounter _scoreCounter;

    public void Init(Game game, ScoreCounter scoreCounter)
    {
        _game = game;
        _scoreCounter = scoreCounter;

        _game.Ended += Show;
        _restartButton.onClick.AddListener(Restart);
        Hide();
    }

    private void OnDestroy()
    {
        if (_game != null)
        {
            _game.Ended -= Show;
        }

        _restartButton.onClick.RemoveListener(Restart);
    }

    private void Show()
    {
        int totalSeconds = Mathf.FloorToInt(_game.PlayTime);

        _scoreText.text = NumberText.Group(_scoreCounter.Score);
        _killCountText.text = _scoreCounter.KillCount.ToString();
        _timeText.text = string.Format(_timeFormat, totalSeconds / SecondsInMinute, totalSeconds % SecondsInMinute);

        _group.alpha = 1f;
        _group.interactable = true;
        _group.blocksRaycasts = true;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Hide()
    {
        _group.alpha = 0f;
        _group.interactable = false;
        _group.blocksRaycasts = false;
    }

    private void Restart()
    {
        _game.Restart();
    }
}
